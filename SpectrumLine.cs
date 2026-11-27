namespace SDRSharp.RTTY
{
    // One display spectrum with the decoder state it was computed with. Frequencies in Hz from the VFO frequency.
    public sealed class SpectrumLine
    {
        public const int Length = SpectrumMonitor.FFTSize;

        // dBFS, FFT bins with 0 Hz at Length / 2, covering -SampleRate / 2 .. +SampleRate / 2.
        public float[] Power { get; } = new float[Length];

        public double SampleRate { get; set; }

        // The part of the spectrum to show: the channel filter passband.
        public double SpanLow { get; set; }

        public double SpanHigh { get; set; }

        public double CenterOffset { get; set; }

        public double MarkOffset { get; set; }

        public double SpaceOffset { get; set; }
    }
}
