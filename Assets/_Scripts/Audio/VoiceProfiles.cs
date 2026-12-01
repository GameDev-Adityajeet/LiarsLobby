using System;
using System.Collections.Generic;

public sealed class VoiceProfile
{
    public Waveform Wave { get; }
    public float BaseHz { get; }
    public float Seconds { get; }
    public float Volume { get; }

    public VoiceProfile(Waveform wave, float baseHz, float seconds, float volume)
    {
        if (float.IsNaN(baseHz) || baseHz < 50f || baseHz > 2000f)
        {
            throw new ArgumentOutOfRangeException(nameof(baseHz), "The pitch must be between 50 and 2000 Hz.");
        }

        if (float.IsNaN(seconds) || seconds < 0.02f || seconds > 0.2f)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), "A blip must last between 0.02 and 0.2 seconds.");
        }

        if (float.IsNaN(volume) || volume < 0f || volume > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(volume), "Volume must be between 0 and 1.");
        }

        Wave = wave;
        BaseHz = baseHz;
        Seconds = seconds;
        Volume = volume;
    }
}

public sealed class VoiceCatalog
{
    private readonly Dictionary<string, VoiceProfile> _voices = new Dictionary<string, VoiceProfile>();
    private readonly VoiceProfile _fallback;

    public VoiceCatalog(IEnumerable<KeyValuePair<string, VoiceProfile>> voices, VoiceProfile fallback)
    {
        if (voices == null)
        {
            throw new ArgumentNullException(nameof(voices));
        }

        _fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));

        foreach (KeyValuePair<string, VoiceProfile> entry in voices)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || entry.Value == null)
            {
                throw new ArgumentException("Every voice needs a guard id and a profile.", nameof(voices));
            }

            if (_voices.ContainsKey(entry.Key))
            {
                throw new ArgumentException("Duplicate guard id '" + entry.Key + "'.", nameof(voices));
            }

            _voices.Add(entry.Key, entry.Value);
        }
    }

    public VoiceProfile Get(string guardId)
    {
        if (!string.IsNullOrEmpty(guardId) && _voices.TryGetValue(guardId, out VoiceProfile voice))
        {
            return voice;
        }

        return _fallback;
    }

    public static VoiceCatalog CreateDefault()
    {
        return new VoiceCatalog(
            new Dictionary<string, VoiceProfile>
            {
                { "g_gus", new VoiceProfile(Waveform.Square, 130f, 0.05f, 0.30f) },
                { "g_marcus", new VoiceProfile(Waveform.Triangle, 520f, 0.035f, 0.30f) },
                { "g_dolores", new VoiceProfile(Waveform.Sine, 190f, 0.07f, 0.40f) },
                { "g_vince", new VoiceProfile(Waveform.Square, 440f, 0.045f, 0.22f) },
                { "g_helga", new VoiceProfile(Waveform.Square, 300f, 0.04f, 0.25f) },
                { "g_nina", new VoiceProfile(Waveform.Triangle, 700f, 0.035f, 0.30f) }
            },
            new VoiceProfile(Waveform.Triangle, 330f, 0.045f, 0.30f));
    }
}

public static class VoiceDesigner
{
    public const int VariantCount = 4;

    private static readonly int[] Offsets = { 0, 2, -2, 4 };

    public static float[] Render(VoiceProfile profile, int variant)
    {
        if (profile == null)
        {
            throw new ArgumentNullException(nameof(profile));
        }

        int index = ((variant % VariantCount) + VariantCount) % VariantCount;
        float hz = profile.BaseHz * (float)Math.Pow(2.0, Offsets[index] / 12.0);

        return ToneSynth.Tone(profile.Wave, hz, profile.Seconds, profile.Volume, 0.002f, 0.015f);
    }
}

public interface IVoicePlayer
{
    void PlayVoice(VoiceProfile voice, int variant);
}

public sealed class BlipPacer
{
    private const int MaxTracked = 10000;

    private readonly int _step;
    private int _last;

    public BlipPacer(int step)
    {
        if (step < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "The step must be at least one character.");
        }

        _step = step;
    }

    public bool ShouldBlip(int visibleCharacters, bool isTyping)
    {
        if (!isTyping || visibleCharacters > MaxTracked)
        {
            _last = 0;
            return false;
        }

        if (visibleCharacters < _last)
        {
            _last = 0;
        }

        if (visibleCharacters - _last >= _step)
        {
            _last = visibleCharacters;
            return true;
        }

        return false;
    }
}