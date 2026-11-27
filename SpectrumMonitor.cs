using SDRSharp.Radio;
using System;

namespace SDRSharp.RTTY
{
    // Display spectrum of an IQ stream: FFTSize-point windowed FFTs every HopSize samples, in dBFS, smoothed over
    // time, handed to a sink. The caller fills Line's rate and marker fields.
    public unsafe class SpectrumMonitor : IDisposable
    {
        public const int FFTSize = 2048;

        private const int HopSize = FFTSize / 2;
        private const float Smoothing = 0.3f; // weight of the newest spectrum (display only)

        private readonly SpectrumLine _line = new SpectrumLine();
        private UnsafeBuffer _history;
        private UnsafeBuffer _fftBuffer;
        private UnsafeBuffer _window;
        private UnsafeBuffer _power;
        private float _compensation;
        private int _fill;
        private bool _hasLine;
        private bool _newLine;

        public SpectrumMonitor()
        {
            _history = UnsafeBuffer.Create(FFTSize, sizeof(Complex));
            _fftBuffer = UnsafeBuffer.Create(FFTSize, sizeof(Complex));
            _window = UnsafeBuffer.Create(FFTSize, sizeof(float));
            _power = UnsafeBuffer.Create(FFTSize, sizeof(float));

            var window = FilterBuilder.MakeWindow(WindowType.BlackmanHarris4, FFTSize);
            fixed (float* windowPtr = window)
            {
                Utils.Memcpy(_window, windowPtr, FFTSize * sizeof(float));
            }
            _compensation = FilterBuilder.GetDBFSCompensation(window);
        }

        public SpectrumLine Line => _line;

        public void Reset()
        {
            _fill = 0;
            _hasLine = false;
            _newLine = false;
        }

        // true once after a Process call that computed at least one spectrum.
        public bool TakeNewLine()
        {
            var newLine = _newLine;
            _newLine = false;
            return newLine;
        }

        // input: Complex, at least length elements, at Line.SampleRate. The history is shifted by HopSize after
        // each FFT (FFTSize - HopSize samples moved per HopSize new samples: 1 per new sample).
        public void Process(UnsafeBuffer input, int length, ISpectrumSink sink)
        {
            var inputPtr = (Complex*)input;
            var historyPtr = (Complex*)_history;
            var offset = 0;

            while (offset < length)
            {
                var count = Math.Min(FFTSize - _fill, length - offset);
                Utils.Memcpy(historyPtr + _fill, inputPtr + offset, count * sizeof(Complex));
                _fill += count;
                offset += count;

                if (_fill == FFTSize)
                {
                    Analyse(sink);
                    Utils.Memcpy(historyPtr, historyPtr + HopSize, (FFTSize - HopSize) * sizeof(Complex));
                    _fill = FFTSize - HopSize;
                }
            }
        }

        private void Analyse(ISpectrumSink sink)
        {
            var fftPtr = (Complex*)_fftBuffer;
            var powerPtr = (float*)_power;

            Utils.Memcpy(fftPtr, _history, FFTSize * sizeof(Complex));
            Fourier.ApplyFFTWindow(fftPtr, (float*)_window, FFTSize);
            Fourier.ForwardTransform(fftPtr, FFTSize);
            Fourier.SpectrumPower(fftPtr, powerPtr, FFTSize, _compensation);

            var power = _line.Power;
            if (_hasLine)
            {
                for (var i = 0; i < FFTSize; i++)
                {
                    power[i] += Smoothing * (powerPtr[i] - power[i]);
                }
            }
            else
            {
                for (var i = 0; i < FFTSize; i++)
                {
                    power[i] = powerPtr[i];
                }
                _hasLine = true;
            }
            _newLine = true;

            if (sink != null)
            {
                sink.AddLine(_line);
            }
        }

        public void Dispose()
        {
            if (_history != null)
            {
                _history.Dispose();
                _history = null;
            }
            if (_fftBuffer != null)
            {
                _fftBuffer.Dispose();
                _fftBuffer = null;
            }
            if (_window != null)
            {
                _window.Dispose();
                _window = null;
            }
            if (_power != null)
            {
                _power.Dispose();
                _power = null;
            }
        }
    }
}
