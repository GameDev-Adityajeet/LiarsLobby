using System;

public static class ToneSynth
{
    public const int SampleRate = 22050;
    public const float PeakLimit = 0.95f;

    private const float MinEdgeSeconds = 0.004f;
    private const float MaxSeconds = 30f;

    public static float Hz(int semitonesFromA4)
    {
        return 440f * (float)Math.Pow(2.0, semitonesFromA4 / 12.0);
    }

    public static float[] Silence(float seconds)
    {
        CheckSeconds(seconds);
        return new float[SampleCount(seconds)];
    }

    public static float[] Tone(
        Waveform wave,
        float frequency,
        float seconds,
        float volume,
        float attack = 0.005f,
        float release = 0.02f,
        int noiseSeed = 1)
    {
        return Slide(wave, frequency, frequency, seconds, volume, attack, release, noiseSeed);
    }

    public static float[] Slide(
        Waveform wave,
        float fromHz,
        float toHz,
        float seconds,
        float volume,
        float attack = 0.005f,
        float release = 0.02f,
        int noiseSeed = 1)
    {
        CheckSeconds(seconds);

        if (float.IsNaN(volume) || volume < 0f || volume > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(volume), "Volume must be between 0 and 1.");
        }

        if (wave != Waveform.Noise)
        {
            CheckFrequency(fromHz, nameof(fromHz));
            CheckFrequency(toHz, nameof(toHz));
        }

        int count = SampleCount(seconds);
        float[] samples = new float[count];
        System.Random noise = new System.Random(noiseSeed);

        float attackSamples = Math.Max(MinEdgeSeconds, attack) * SampleRate;
        float releaseSamples = Math.Max(MinEdgeSeconds, release) * SampleRate;
        float edgeTotal = attackSamples + releaseSamples;

        if (edgeTotal > count)
        {
            float scale = count / edgeTotal;
            attackSamples *= scale;
            releaseSamples *= scale;
        }

        double phase = 0.0;
        const double TwoPi = Math.PI * 2.0;

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);
            double hz = fromHz + (toHz - fromHz) * t;

            phase += TwoPi * hz / SampleRate;

            if (phase > TwoPi)
            {
                phase -= TwoPi;
            }

            float raw = WaveValue(wave, phase, noise);
            float attackRamp = Math.Min(1f, i / Math.Max(1f, attackSamples));
            float releaseRamp = Math.Min(1f, (count - 1 - i) / Math.Max(1f, releaseSamples));
            float envelope = Math.Min(attackRamp, releaseRamp);

            samples[i] = raw * envelope * volume;
        }

        return samples;
    }

    public static float[] Concat(params float[][] parts)
    {
        if (parts == null)
        {
            throw new ArgumentNullException(nameof(parts));
        }

        int total = 0;

        foreach (float[] part in parts)
        {
            total += part.Length;
        }

        float[] result = new float[total];
        int offset = 0;

        foreach (float[] part in parts)
        {
            Array.Copy(part, 0, result, offset, part.Length);
            offset += part.Length;
        }

        return result;
    }

    public static float[] Mix(params float[][] tracks)
    {
        if (tracks == null)
        {
            throw new ArgumentNullException(nameof(tracks));
        }

        int longest = 0;

        foreach (float[] track in tracks)
        {
            longest = Math.Max(longest, track.Length);
        }

        float[] result = new float[longest];

        foreach (float[] track in tracks)
        {
            for (int i = 0; i < track.Length; i++)
            {
                result[i] += track[i];
            }
        }

        Limit(result);
        return result;
    }

    public static void AddAt(float[] target, float[] source, float offsetSeconds)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        int start = (int)Math.Round(offsetSeconds * SampleRate);

        for (int i = 0; i < source.Length; i++)
        {
            int index = start + i;

            if (index >= target.Length)
            {
                break;
            }

            if (index >= 0)
            {
                target[index] += source[i];
            }
        }
    }

    public static void Limit(float[] samples)
    {
        float peak = 0f;

        foreach (float sample in samples)
        {
            peak = Math.Max(peak, Math.Abs(sample));
        }

        if (peak <= PeakLimit)
        {
            return;
        }

        float scale = PeakLimit / peak;

        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] *= scale;
        }
    }

    private static float WaveValue(Waveform wave, double phase, System.Random noise)
    {
        switch (wave)
        {
            case Waveform.Sine:
                return (float)Math.Sin(phase);

            case Waveform.Square:
                return phase < Math.PI ? 1f : -1f;

            case Waveform.Triangle:
                return (float)(2.0 / Math.PI * Math.Asin(Math.Sin(phase)));

            default:
                return (float)(noise.NextDouble() * 2.0 - 1.0);
        }
    }

    private static int SampleCount(float seconds)
    {
        return Math.Max(2, (int)Math.Round(seconds * SampleRate));
    }

    private static void CheckSeconds(float seconds)
    {
        if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds <= 0f || seconds > MaxSeconds)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), "Seconds must be above 0 and at most " + MaxSeconds + ".");
        }
    }

    private static void CheckFrequency(float hz, string name)
    {
        if (float.IsNaN(hz) || float.IsInfinity(hz) || hz <= 0f)
        {
            throw new ArgumentOutOfRangeException(name, "A tone needs a frequency above 0.");
        }
    }
}