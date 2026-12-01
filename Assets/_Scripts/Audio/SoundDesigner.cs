using System;

public static class SoundDesigner
{
    private const int Rest = int.MinValue;

    public static float[] Render(SoundId id)
    {
        switch (id)
        {
            case SoundId.ChipTap:
                return ToneSynth.Tone(Waveform.Triangle, 660f, 0.06f, 0.5f);

            case SoundId.ButtonClick:
                return ToneSynth.Tone(Waveform.Square, 440f, 0.04f, 0.25f);

            case SoundId.Blip:
                return ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(3), 0.09f, 0.45f);

            case SoundId.Hooked:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(3), 0.07f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(7), 0.07f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(10), 0.12f, 0.5f));

            case SoundId.Annoyed:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Square, 196f, 0.1f, 0.35f),
                    ToneSynth.Tone(Waveform.Square, 147f, 0.16f, 0.35f));

            case SoundId.Pass:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(3), 0.09f, 0.55f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(7), 0.09f, 0.55f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(10), 0.09f, 0.55f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(15), 0.25f, 0.55f));

            case SoundId.Caught:
                return ToneSynth.Mix(
                    ToneSynth.Slide(Waveform.Square, 400f, 90f, 0.45f, 0.4f),
                    ToneSynth.Tone(Waveform.Noise, 1f, 0.12f, 0.25f));

            case SoundId.GateStart:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Sine, 330f, 0.1f, 0.5f),
                    ToneSynth.Tone(Waveform.Sine, 440f, 0.16f, 0.5f));

            case SoundId.TimeTick:
                return ToneSynth.Tone(Waveform.Square, 1000f, 0.03f, 0.25f, 0.002f, 0.01f);

            case SoundId.TimeUp:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Square, 220f, 0.15f, 0.4f),
                    ToneSynth.Silence(0.06f),
                    ToneSynth.Tone(Waveform.Square, 220f, 0.15f, 0.4f),
                    ToneSynth.Silence(0.06f),
                    ToneSynth.Tone(Waveform.Square, 220f, 0.25f, 0.4f));

            case SoundId.VaultCracked:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(3), 0.08f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(7), 0.08f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(10), 0.08f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(15), 0.08f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(19), 0.08f, 0.5f),
                    ToneSynth.Mix(
                        ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(15), 0.6f, 0.4f, 0.01f, 0.2f),
                        ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(19), 0.6f, 0.35f, 0.01f, 0.2f),
                        ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(22), 0.6f, 0.3f, 0.01f, 0.2f)));

            case SoundId.RunFailed:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(-2), 0.15f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(-5), 0.15f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(-9), 0.15f, 0.5f),
                    ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(-14), 0.4f, 0.5f, 0.01f, 0.15f));

            case SoundId.Bark:
                return ToneSynth.Concat(
                    ToneSynth.Tone(Waveform.Triangle, 392f, 0.05f, 0.3f),
                    ToneSynth.Tone(Waveform.Triangle, 330f, 0.06f, 0.3f));

            default:
                throw new ArgumentOutOfRangeException(nameof(id), "No recipe for sound " + id + ".");
        }
    }

    public static float[] RenderMusic(MusicId id)
    {
        switch (id)
        {
            case MusicId.Lobby:
                return RenderLoop(
                    84f,
                    new[] { -24, -17, -24, -17, -21, -14, -19, -17 },
                    new[] { Rest, 0, Rest, 3, Rest, 7, Rest, 3 },
                    Waveform.Sine,
                    0.22f);

            case MusicId.Run:
                return RenderLoop(
                    132f,
                    new[] { -24, -24, -17, -24, -21, -21, -14, -21 },
                    new[] { 0, Rest, 3, 0, 7, Rest, 3, Rest },
                    Waveform.Square,
                    0.12f);

            default:
                throw new ArgumentOutOfRangeException(nameof(id), "No recipe for music " + id + ".");
        }
    }

    private static float[] RenderLoop(float bpm, int[] bass, int[] lead, Waveform leadWave, float leadVolume)
    {
        int[] transpose = { 0, 0, 5, 0 };
        float stepSeconds = 60f / bpm / 2f;
        int stepsPerBar = bass.Length;
        int totalSteps = stepsPerBar * transpose.Length;

        float[] buffer = new float[(int)Math.Round(totalSteps * stepSeconds * ToneSynth.SampleRate)];

        for (int step = 0; step < totalSteps; step++)
        {
            int bar = step / stepsPerBar;
            int index = step % stepsPerBar;
            int shift = transpose[bar];
            float start = step * stepSeconds;

            ToneSynth.AddAt(
                buffer,
                ToneSynth.Tone(Waveform.Triangle, ToneSynth.Hz(bass[index] + shift), stepSeconds * 0.9f, 0.5f, 0.01f, 0.08f),
                start);

            if (lead[index] != Rest)
            {
                ToneSynth.AddAt(
                    buffer,
                    ToneSynth.Tone(leadWave, ToneSynth.Hz(lead[index] + shift), stepSeconds * 0.7f, leadVolume, 0.01f, 0.06f),
                    start);
            }
        }

        ToneSynth.Limit(buffer);
        return buffer;
    }
}