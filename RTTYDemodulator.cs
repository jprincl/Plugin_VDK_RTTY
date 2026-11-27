using SDRSharp.Radio;
using System;

namespace SDRSharp.RTTY
{
    // FSK demodulator with asynchronous framing: the signal centred on CenterOffset is moved to 0 Hz, decimated,
    // split by a mark and a space band-pass filter, and every character frame (start bit, 5 data bits, stop bit)
    // is returned as a 5-bit ITA2 code.
    // Bit decision (ATC): each tone's magnitude is placed between its own noise floor and its own envelope, so a tone
    // faded on its own still decides against its own levels: v = (m' - Am / 2) Am - (s' - As / 2) As, with
    // Am = envelope - noise, m' = magnitude - noise clipped to [0, Am] (same for space); v > 0 = mark.
    // Squelch: ratio of the stronger to the weaker tone power, averaged; about 4.8 dB on noise alone (two independent
    // exponential powers: mean of the max 1.5, of the min 0.5).
    public unsafe class RTTYDemodulator : IDisposable
    {
        public const int DecimationRatio = 4;

        private const int BitCount = 7; // start bit, 5 data bits, stop bit
        private const int StopBit = 6;
        private const double FilterLength = 2.0; // bits
        private const double FilterBandwidth = 1.0; // x baud rate
        private const double WindowStart = 0.25; // fraction of a bit: each bit is averaged over its middle half
        private const double WindowEnd = 0.75;
        private const double AFCThreshold = 0.5; // |d|, d = (mark - space) / (mark + space)
        private const double AFCTimeConstant = 0.3; // sec of clear mark or space
        private const double EnvelopeAttack = 0.25; // bits: envelope rise, noise floor fall
        private const double EnvelopeDecay = 16.0; // bits
        private const double NoiseRise = 48.0; // bits
        private const double SquelchTimeConstant = 0.25; // sec
        private const float SquelchOpen = 9.0f; // dB, tone power ratio
        private const float SquelchClose = 7.0f; // dB

        private readonly double[] _bitSums = new double[BitCount];
        private ComplexDecimator _decimator;
        private ComplexFilter _markFilter;
        private ComplexFilter _spaceFilter;
        private UnsafeBuffer _workBuffer;
        private UnsafeBuffer _markBuffer;
        private UnsafeBuffer _spaceBuffer;
        private double _inputRate;
        private double _demodulatorRate;
        private double _markOffset;
        private double _spaceOffset;
        private double _samplesPerBit;
        private double _afcAlpha;
        private double _attackAlpha;
        private double _decayAlpha;
        private double _noiseAlpha;
        private double _squelchAlpha;
        private double _squelchOpenRatio;
        private double _squelchCloseRatio;
        private double _markEnvelope;
        private double _markNoise;
        private double _spaceEnvelope;
        private double _spaceNoise;
        private double _strongPower;
        private double _weakPower;
        private double _centerOffset;
        private double _spanLow;
        private double _spanHigh;
        private double _phase;
        private double _bitTime;
        private bool _afc;
        private bool _squelch;
        private bool _squelchOpen;
        private bool _hunting = true;
        private bool _startChecked;
        private bool _lastWasMark;
        private Complex _lastMark;
        private Complex _lastSpace;

        // Hz from the VFO frequency: the centre between mark and space.
        public double CenterOffset
        {
            get { return _centerOffset; }
            set
            {
                _centerOffset = value;
            }
        }

        public bool AFC
        {
            get { return _afc; }
            set
            {
                _afc = value;
            }
        }

        // true: characters are returned, and the AFC fine loop runs, only while the squelch is open.
        public bool Squelch
        {
            get { return _squelch; }
            set
            {
                _squelch = value;
            }
        }

        public bool SquelchIsOpen => _squelchOpen;

        // dB: averaged power of the stronger tone over the weaker one (the squelch's measure).
        public double ToneRatio => _weakPower > 0.0 ? 10.0 * Math.Log10(_strongPower / _weakPower) : 0.0;

        // inputRate: rate of the IQ given to Process, Hz. shift: Hz between mark and space. Mark is the higher
        // frequency, the lower one with reverse.
        public void Configure(double inputRate, double shift, double baudRate, bool reverse)
        {
            _inputRate = inputRate;
            _demodulatorRate = inputRate / DecimationRatio;
            _markOffset = reverse ? -shift * 0.5 : shift * 0.5;
            _spaceOffset = -_markOffset;
            _samplesPerBit = _demodulatorRate / baudRate;
            _afcAlpha = Utils.GetAlphaFactor(_demodulatorRate, AFCTimeConstant);
            _attackAlpha = Math.Min(1.0 / (EnvelopeAttack * _samplesPerBit), 1.0);
            _decayAlpha = Math.Min(1.0 / (EnvelopeDecay * _samplesPerBit), 1.0);
            _noiseAlpha = Math.Min(1.0 / (NoiseRise * _samplesPerBit), 1.0);
            _squelchAlpha = Utils.GetAlphaFactor(_demodulatorRate, SquelchTimeConstant);
            _squelchOpenRatio = Fourier.DecibelToPowerRatio(SquelchOpen);
            _squelchCloseRatio = Fourier.DecibelToPowerRatio(SquelchClose);
            _markEnvelope = 0.0;
            _markNoise = 0.0;
            _spaceEnvelope = 0.0;
            _spaceNoise = 0.0;
            _strongPower = 0.0;
            _weakPower = 0.0;
            _squelchOpen = false;

            var filterOrder = (int)(FilterLength * _samplesPerBit);
            var bandwidth = baudRate * FilterBandwidth;

            if (_markFilter != null)
            {
                _markFilter.Dispose();
            }
            _markFilter = new ComplexFilter(FilterBuilder.MakeComplexKernel(_demodulatorRate, filterOrder, bandwidth, _markOffset, WindowType.Hamming));

            if (_spaceFilter != null)
            {
                _spaceFilter.Dispose();
            }
            _spaceFilter = new ComplexFilter(FilterBuilder.MakeComplexKernel(_demodulatorRate, filterOrder, bandwidth, _spaceOffset, WindowType.Hamming));

            if (_decimator != null)
            {
                _decimator.Dispose();
            }
            _decimator = new ComplexDecimator(DecimationRatio);

            Reset();
        }

        // The AFC keeps the centre inside [low, high], Hz from the VFO frequency.
        public void SetSpan(double low, double high)
        {
            _spanLow = low;
            _spanHigh = high;
        }

        // Drops the character being received; the next start bit starts a new frame.
        public void Reset()
        {
            _hunting = true;
            _lastWasMark = false;
            _lastMark = 0.0f;
            _lastSpace = 0.0f;
        }

        // input: Complex, at least length elements, at the rate given to Configure; not modified.
        // codes: receives the 5-bit codes of the frames completed in this call. Returns their count.
        public int Process(UnsafeBuffer input, int length, int[] codes)
        {
            if (_workBuffer == null || _workBuffer.Length < length)
            {
                if (_workBuffer != null)
                {
                    _workBuffer.Dispose();
                }
                _workBuffer = UnsafeBuffer.Create(length, sizeof(Complex));
            }
            var decimatedLength = length / DecimationRatio + 2;
            if (_markBuffer == null || _markBuffer.Length < decimatedLength)
            {
                if (_markBuffer != null)
                {
                    _markBuffer.Dispose();
                }
                _markBuffer = UnsafeBuffer.Create(decimatedLength, sizeof(Complex));
                if (_spaceBuffer != null)
                {
                    _spaceBuffer.Dispose();
                }
                _spaceBuffer = UnsafeBuffer.Create(decimatedLength, sizeof(Complex));
            }

            var inputPtr = (Complex*)input;
            var workPtr = (Complex*)_workBuffer;
            var markPtr = (Complex*)_markBuffer;
            var spacePtr = (Complex*)_spaceBuffer;

            var phase = _phase;
            var step = -2.0 * Math.PI * _centerOffset / _inputRate;
            for (var i = 0; i < length; i++)
            {
                workPtr[i] = inputPtr[i] * Complex.FromAngle(phase);
                phase += step;
            }
            _phase = phase % (2.0 * Math.PI);

            var n = _decimator.Process(workPtr, length);
            _markFilter.Process(workPtr, markPtr, n);
            _spaceFilter.Process(workPtr, spacePtr, n);

            var afc = _afc;
            var squelch = _squelch;
            var squelchOpen = _squelchOpen;
            var attackAlpha = _attackAlpha;
            var decayAlpha = _decayAlpha;
            var noiseAlpha = _noiseAlpha;
            var squelchAlpha = _squelchAlpha;
            var squelchOpenRatio = _squelchOpenRatio;
            var squelchCloseRatio = _squelchCloseRatio;
            var markEnvelope = _markEnvelope;
            var markNoise = _markNoise;
            var spaceEnvelope = _spaceEnvelope;
            var spaceNoise = _spaceNoise;
            var strongPower = _strongPower;
            var weakPower = _weakPower;
            var hzPerRadian = _demodulatorRate / (2.0 * Math.PI);
            var markOffset = _markOffset;
            var spaceOffset = _spaceOffset;
            var samplesPerBit = _samplesPerBit;
            var frameEnd = (StopBit + WindowEnd) * samplesPerBit;
            var bitSums = _bitSums;
            var hunting = _hunting;
            var startChecked = _startChecked;
            var lastWasMark = _lastWasMark;
            var bitTime = _bitTime;
            var lastMark = _lastMark;
            var lastSpace = _lastSpace;
            var errorSum = 0.0;
            var errorCount = 0;
            var count = 0;

            for (var i = 0; i < n; i++)
            {
                var mark = markPtr[i];
                var space = spacePtr[i];
                var m = mark.Modulus();
                var s = space.Modulus();
                var sum = m + s;
                var d = sum > 0.0f ? (m - s) / sum : 0.0f;

                markEnvelope += (m > markEnvelope ? attackAlpha : decayAlpha) * (m - markEnvelope);
                markNoise += (m < markNoise ? attackAlpha : noiseAlpha) * (m - markNoise);
                spaceEnvelope += (s > spaceEnvelope ? attackAlpha : decayAlpha) * (s - spaceEnvelope);
                spaceNoise += (s < spaceNoise ? attackAlpha : noiseAlpha) * (s - spaceNoise);
                var markRange = Math.Max(markEnvelope - markNoise, 0.0);
                var spaceRange = Math.Max(spaceEnvelope - spaceNoise, 0.0);
                var markLevel = Math.Min(Math.Max(m - markNoise, 0.0), markRange);
                var spaceLevel = Math.Min(Math.Max(s - spaceNoise, 0.0), spaceRange);
                var v = (markLevel - 0.5 * markRange) * markRange - (spaceLevel - 0.5 * spaceRange) * spaceRange;

                var markPower = m * m;
                var spacePower = s * s;
                strongPower += squelchAlpha * (Math.Max(markPower, spacePower) - strongPower);
                weakPower += squelchAlpha * (Math.Min(markPower, spacePower) - weakPower);
                if (squelchOpen)
                {
                    if (strongPower < squelchCloseRatio * weakPower)
                    {
                        squelchOpen = false;
                    }
                }
                else if (strongPower > squelchOpenRatio * weakPower)
                {
                    squelchOpen = true;
                }

                if (afc && (!squelch || squelchOpen))
                {
                    if (d > AFCThreshold)
                    {
                        errorSum += (mark * ~lastMark).Argument() * hzPerRadian - markOffset;
                        errorCount++;
                    }
                    else if (d < -AFCThreshold)
                    {
                        errorSum += (space * ~lastSpace).Argument() * hzPerRadian - spaceOffset;
                        errorCount++;
                    }
                }
                lastMark = mark;
                lastSpace = space;

                if (hunting)
                {
                    var isMark = v > 0.0;
                    if (lastWasMark && !isMark)
                    {
                        hunting = false;
                        startChecked = false;
                        bitTime = 0.0;
                        for (var k = 0; k < BitCount; k++)
                        {
                            bitSums[k] = 0.0;
                        }
                    }
                    lastWasMark = isMark;
                }
                else if (bitTime < frameEnd)
                {
                    bitTime += 1.0;
                    var position = bitTime / samplesPerBit;
                    var bit = (int)position;
                    var fraction = position - bit;
                    if (bit < BitCount && fraction >= WindowStart && fraction < WindowEnd)
                    {
                        bitSums[bit] += v;
                    }
                    if (!startChecked && position >= WindowEnd)
                    {
                        startChecked = true;
                        if (bitSums[0] >= 0.0)
                        {
                            hunting = true;
                            lastWasMark = v > 0.0;
                        }
                    }
                }
                else
                {
                    if (bitSums[StopBit] > 0.0 && (!squelch || squelchOpen) && count < codes.Length)
                    {
                        var code = 0;
                        for (var k = 0; k < 5; k++)
                        {
                            if (bitSums[k + 1] > 0.0)
                            {
                                code |= 1 << k;
                            }
                        }
                        codes[count] = code;
                        count++;
                    }
                    hunting = true;
                    lastWasMark = v > 0.0;
                }
            }

            _squelchOpen = squelchOpen;
            _markEnvelope = markEnvelope;
            _markNoise = markNoise;
            _spaceEnvelope = spaceEnvelope;
            _spaceNoise = spaceNoise;
            _strongPower = strongPower;
            _weakPower = weakPower;
            _hunting = hunting;
            _startChecked = startChecked;
            _lastWasMark = lastWasMark;
            _bitTime = bitTime;
            _lastMark = lastMark;
            _lastSpace = lastSpace;

            if (errorCount > 0)
            {
                // First-order loop: errorCount steps of y += alpha * (error - y) applied at once.
                var gain = 1.0 - Math.Pow(1.0 - _afcAlpha, errorCount);
                var center = _centerOffset + errorSum / errorCount * gain;
                if (_spanHigh > _spanLow)
                {
                    center = Math.Min(Math.Max(center, _spanLow), _spanHigh);
                }
                _centerOffset = center;
            }

            return count;
        }

        public void Dispose()
        {
            if (_markFilter != null)
            {
                _markFilter.Dispose();
                _markFilter = null;
            }
            if (_spaceFilter != null)
            {
                _spaceFilter.Dispose();
                _spaceFilter = null;
            }
            if (_decimator != null)
            {
                _decimator.Dispose();
                _decimator = null;
            }
            if (_workBuffer != null)
            {
                _workBuffer.Dispose();
                _workBuffer = null;
            }
            if (_markBuffer != null)
            {
                _markBuffer.Dispose();
                _markBuffer = null;
            }
            if (_spaceBuffer != null)
            {
                _spaceBuffer.Dispose();
                _spaceBuffer = null;
            }
        }
    }
}
