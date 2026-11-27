using System;

namespace SDRSharp.RTTY
{
    // Coarse AFC: finds the strongest pair of tones one shift apart in a display spectrum. The pair's score is the sum
    // of the two tones' levels in dB (the product of their powers), so a single carrier does not score as a pair.
    public class ToneSearch
    {
        private const float MinToneLevel = 8.0f; // dB above the mean level of the span, both tones

        // line: the spectrum and its span. Searches centres within center +/- range (Hz from the VFO frequency).
        // Returns true and the pair's centre when both tones stand MinToneLevel above the span's mean.
        public bool Find(SpectrumLine line, double center, double shift, double range, out double found)
        {
            found = center;

            var power = line.Power;
            var length = SpectrumLine.Length;
            var rate = line.SampleRate;
            if (rate <= 0.0 || line.SpanHigh <= line.SpanLow)
            {
                return false;
            }
            var binWidth = rate / length;

            var first = BinOf(line.SpanLow, rate, length);
            var last = BinOf(line.SpanHigh, rate, length);
            var mean = 0.0;
            for (var i = first; i <= last; i++)
            {
                mean += power[i];
            }
            mean /= last - first + 1;

            var bestScore = double.MinValue;
            var bestCenter = center;
            var bestLow = 0.0f;
            var bestHigh = 0.0f;
            var halfShift = shift * 0.5;
            for (var candidate = center - range; candidate <= center + range; candidate += binWidth)
            {
                var low = BinOf(candidate - halfShift, rate, length);
                var high = BinOf(candidate + halfShift, rate, length);
                if (low < first + 1 || high > last - 1)
                {
                    continue;
                }
                var lowLevel = Math.Max(power[low - 1], Math.Max(power[low], power[low + 1]));
                var highLevel = Math.Max(power[high - 1], Math.Max(power[high], power[high + 1]));
                var score = (double)lowLevel + highLevel;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestCenter = candidate;
                    bestLow = lowLevel;
                    bestHigh = highLevel;
                }
            }

            if (bestScore == double.MinValue || bestLow < mean + MinToneLevel || bestHigh < mean + MinToneLevel)
            {
                return false;
            }
            found = bestCenter;
            return true;
        }

        // Bin of a frequency in a spectrum with 0 Hz at length / 2, clamped to the spectrum.
        private static int BinOf(double frequency, double rate, int length)
        {
            var bin = (int)Math.Round(length / 2 + frequency / rate * length);
            return Math.Min(Math.Max(bin, 0), length - 1);
        }
    }
}
