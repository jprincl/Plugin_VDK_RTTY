using SDRSharp.Radio;
using System;
using System.Threading;

namespace SDRSharp.RTTY
{
    // DecimatedAndFilteredIQ hook: the channel IQ goes through a circular buffer to a worker thread that resamples it
    // to AnalysisRate, computes the display spectrum and decodes RTTY into a text FIFO read by the UI.
    public unsafe class RTTYProcessor : IIQProcessor, IDisposable
    {
        public const double MinShift = 20.0; // Hz
        public const double MaxShift = 1000.0; // Hz
        public const double MinBaudRate = 10.0; // Bd
        public const double MaxBaudRate = 300.0; // Bd
        public const double MaxCenterOffset = 7000.0; // Hz from the VFO frequency

        private const double AnalysisRate = 16000.0; // Hz
        private const double SpanLimit = 0.45; // x rate: the resampler's protected passband
        private const int BlockLength = 1024;
        private const int SlotCount = 128;
        private const int MaxCodes = 256; // characters per block
        private const double SearchRange = 0.5; // x shift: the coarse AFC looks this far from the centre, both ways
        private const double CoarseStep = 3.0; // FFT bins: a smaller error is left to the fine AFC

        private readonly ITA2Decoder _decoder = new ITA2Decoder();
        private readonly ToneSearch _toneSearch = new ToneSearch();
        private readonly int[] _codes = new int[MaxCodes];
        private volatile bool _enabled;
        private volatile string _failure;
        private volatile bool _rebuildNeeded = true;
        private volatile bool _retuneNeeded = true;
        private volatile bool _gapPending;
        private volatile bool _afc;
        private volatile bool _reverse;
        private volatile bool _unshiftOnSpace;
        private volatile bool _squelch;
        private volatile bool _squelchIsOpen;
        private volatile DetectorType _detectorType;
        private volatile int _filterBandwidth;
        private volatile ISpectrumSink _spectrumSink;
        private double _sampleRate;
        private double _shift = 170.0;
        private double _baudRate = 45.45;
        private double _requestedOffset;
        private double _centerOffset;
        private double _toneRatio;
        private long _lastInputTime;
        private FifoStream _text = new FifoStream(BlockMode.None);
        private ComplexCircularBuffer _ring;
        private Thread _workerThread;
        private RTTYDemodulator _demodulator;
        private SpectrumMonitor _monitor;
        private IQResampler _resampler;
        private UnsafeBuffer _resampledBuffer;
        private UnsafeBuffer _textBuffer;

        public double SampleRate
        {
            get { return _sampleRate; }
            set
            {
                Interlocked.Exchange(ref _sampleRate, value);
                _rebuildNeeded = true;
            }
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        Start();
                        _enabled = true;
                    }
                }
                else
                {
                    _enabled = false;
                    if (_workerThread != null)
                    {
                        Stop();
                    }
                }
            }
        }

        // Hz between mark and space.
        public double Shift
        {
            get { return _shift; }
            set
            {
                var shift = Math.Min(Math.Max(value, MinShift), MaxShift);
                if (_shift != shift)
                {
                    Interlocked.Exchange(ref _shift, shift);
                    _rebuildNeeded = true;
                }
            }
        }

        public double BaudRate
        {
            get { return _baudRate; }
            set
            {
                var baudRate = Math.Min(Math.Max(value, MinBaudRate), MaxBaudRate);
                if (_baudRate != baudRate)
                {
                    Interlocked.Exchange(ref _baudRate, baudRate);
                    _rebuildNeeded = true;
                }
            }
        }

        // false: mark is the higher frequency; true: the lower one.
        public bool Reverse
        {
            get { return _reverse; }
            set
            {
                if (_reverse != value)
                {
                    _reverse = value;
                    _rebuildNeeded = true;
                }
            }
        }

        public bool UnshiftOnSpace
        {
            get { return _unshiftOnSpace; }
            set
            {
                _unshiftOnSpace = value;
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

        // true: decoded characters are kept only while the squelch is open (tone power ratio, RTTYDemodulator).
        public bool Squelch
        {
            get { return _squelch; }
            set
            {
                _squelch = value;
            }
        }

        public bool SquelchIsOpen => _squelchIsOpen;

        // dB, the squelch's measure: averaged power of the stronger tone over the weaker one.
        public double ToneRatio => _toneRatio;

        // Hz from the VFO frequency: the centre between mark and space. The AFC moves it while the decoder runs.
        public double CenterOffset
        {
            get { return _centerOffset; }
            set
            {
                var offset = Math.Min(Math.Max(value, -MaxCenterOffset), MaxCenterOffset);
                Interlocked.Exchange(ref _requestedOffset, offset);
                Interlocked.Exchange(ref _centerOffset, offset);
                _retuneNeeded = true;
            }
        }

        public DetectorType DetectorType
        {
            get { return _detectorType; }
            set
            {
                _detectorType = value;
            }
        }

        // Hz, the host's channel filter: with DetectorType it gives the passband the spectrum shows.
        public int FilterBandwidth
        {
            get { return _filterBandwidth; }
            set
            {
                _filterBandwidth = value;
            }
        }

        public ISpectrumSink SpectrumSink
        {
            get { return _spectrumSink; }
            set
            {
                _spectrumSink = value;
            }
        }

        public string Failure => _failure;

        // Environment.TickCount64 of the last buffer received from the host, ms.
        public long LastInputTime => Interlocked.Read(ref _lastInputTime);

        // Moves the decoded characters (ASCII) queued since the last call into buffer. UI thread. Returns their count.
        public int ReadText(byte[] buffer)
        {
            fixed (byte* bufferPtr = buffer)
            {
                return _text.Read(bufferPtr, buffer.Length);
            }
        }

        public void Process(Complex* buffer, int length)
        {
            Interlocked.Exchange(ref _lastInputTime, Environment.TickCount64);
            if (!_ring.Write(buffer, length, false))
            {
                _gapPending = true;
            }
        }

        private void Start()
        {
            if (_workerThread != null)
            {
                Stop();
            }
            _failure = null;
            _text.Dispose();
            _text = new FifoStream(BlockMode.None);
            _decoder.Reset();
            _demodulator = new RTTYDemodulator();
            _monitor = new SpectrumMonitor();
            _textBuffer = UnsafeBuffer.Create(MaxCodes, sizeof(byte));
            _rebuildNeeded = true;
            _retuneNeeded = true;
            _gapPending = false;
            _ring = new ComplexCircularBuffer(BlockLength, SlotCount);
            _workerThread = new Thread(WorkerProc);
            _workerThread.Name = "RTTY Decoder";
            _workerThread.Start();
        }

        private void Stop()
        {
            _ring.Close();
            _workerThread.Join();
            _workerThread = null;
            _ring.Dispose();

            _demodulator.Dispose();
            _demodulator = null;
            _monitor.Dispose();
            _monitor = null;
            if (_resampler != null)
            {
                _resampler.Dispose();
                _resampler = null;
            }
            if (_resampledBuffer != null)
            {
                _resampledBuffer.Dispose();
                _resampledBuffer = null;
            }
            _textBuffer.Dispose();
            _textBuffer = null;
        }

        private void WorkerProc()
        {
            var ring = _ring;
            var inputRate = 0.0;
            var analysisRate = 0.0;

            while (true)
            {
                var block = ring.Acquire();
                if (block == null)
                {
                    return;
                }

                try
                {
                    if (_rebuildNeeded)
                    {
                        _rebuildNeeded = false;
                        var rate = _sampleRate;
                        if (rate > 0.0 && rate != inputRate)
                        {
                            if (_resampler != null)
                            {
                                _resampler.Dispose();
                            }
                            _resampler = new IQResampler(rate, AnalysisRate);
                            inputRate = rate;
                            analysisRate = _resampler.ActualSampleRate;
                            _monitor.Reset();
                        }
                        if (analysisRate > 0.0)
                        {
                            _demodulator.Configure(analysisRate, _shift, _baudRate, _reverse);
                        }
                    }
                    if (_retuneNeeded)
                    {
                        _retuneNeeded = false;
                        _demodulator.CenterOffset = _requestedOffset;
                    }
                    if (_gapPending)
                    {
                        _gapPending = false;
                        _demodulator.Reset();
                    }

                    if (_resampler == null)
                    {
                        ring.Release();
                        continue;
                    }

                    var resampledLength = (int)Math.Ceiling((BlockLength + 1) * analysisRate / inputRate) + 1;
                    if (_resampledBuffer == null || _resampledBuffer.Length < resampledLength)
                    {
                        if (_resampledBuffer != null)
                        {
                            _resampledBuffer.Dispose();
                        }
                        _resampledBuffer = UnsafeBuffer.Create(resampledLength, sizeof(Complex));
                    }
                    var count = _resampler.Process(block, (Complex*)_resampledBuffer, BlockLength);

                    ring.Release();

                    double spanLow;
                    double spanHigh;
                    GetSpan(inputRate, analysisRate, out spanLow, out spanHigh);

                    _demodulator.SetSpan(spanLow, spanHigh);
                    var afc = _afc;
                    _demodulator.AFC = afc;
                    _demodulator.Squelch = _squelch;
                    var codeCount = _demodulator.Process(_resampledBuffer, count, _codes);
                    var centerOffset = _demodulator.CenterOffset;
                    _squelchIsOpen = _demodulator.SquelchIsOpen;
                    Interlocked.Exchange(ref _toneRatio, _demodulator.ToneRatio);

                    _decoder.UnshiftOnSpace = _unshiftOnSpace;
                    var textPtr = (byte*)_textBuffer;
                    var textLength = 0;
                    for (var i = 0; i < codeCount; i++)
                    {
                        var c = _decoder.Decode(_codes[i]);
                        if (c != ITA2Decoder.NoCharacter)
                        {
                            textPtr[textLength] = (byte)c;
                            textLength++;
                        }
                    }
                    if (textLength > 0)
                    {
                        _text.Write(textPtr, textLength);
                    }

                    var halfShift = _shift * 0.5;
                    var line = _monitor.Line;
                    line.SampleRate = analysisRate;
                    line.SpanLow = spanLow;
                    line.SpanHigh = spanHigh;
                    line.CenterOffset = centerOffset;
                    line.MarkOffset = _reverse ? centerOffset - halfShift : centerOffset + halfShift;
                    line.SpaceOffset = _reverse ? centerOffset + halfShift : centerOffset - halfShift;
                    _monitor.Process(_resampledBuffer, count, _spectrumSink);

                    double found;
                    if (_monitor.TakeNewLine() && afc && _toneSearch.Find(line, centerOffset, _shift, SearchRange * _shift, out found))
                    {
                        if (Math.Abs(found - centerOffset) > CoarseStep * analysisRate / SpectrumLine.Length)
                        {
                            centerOffset = Math.Min(Math.Max(found, spanLow), spanHigh);
                            _demodulator.CenterOffset = centerOffset;
                        }
                    }
                    if (!_retuneNeeded)
                    {
                        Interlocked.Exchange(ref _centerOffset, centerOffset);
                    }
                }
                catch (Exception ex)
                {
                    _failure = ex.Message;
                    _enabled = false;
                    return;
                }
            }
        }

        // The channel filter passband (02-stream-hooks 2.4), inside the band both rates carry.
        private void GetSpan(double inputRate, double analysisRate, out double low, out double high)
        {
            var bandwidth = (double)_filterBandwidth;
            switch (_detectorType)
            {
                case DetectorType.USB:
                    low = 0.0;
                    high = bandwidth;
                    break;

                case DetectorType.LSB:
                    low = -bandwidth;
                    high = 0.0;
                    break;

                default:
                    low = -bandwidth * 0.5;
                    high = bandwidth * 0.5;
                    break;
            }

            var limit = SpanLimit * Math.Min(inputRate, analysisRate);
            low = Math.Max(low, -limit);
            high = Math.Min(high, limit);
            if (high <= low)
            {
                low = -limit;
                high = limit;
            }
        }

        public void Dispose()
        {
            Enabled = false;
            _text.Dispose();
        }
    }
}
