namespace SDRSharp.RTTY
{
    // Receives display spectra from the decoder worker. AddLine runs on the worker thread: it copies the line and
    // returns; the line is reused after the call.
    public interface ISpectrumSink
    {
        void AddLine(SpectrumLine line);
    }
}
