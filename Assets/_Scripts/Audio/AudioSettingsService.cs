using System;

public sealed class AudioSettingsService
{
    private readonly ISaveService _save;
    private readonly IAudioSettings _audio;

    public int SfxPercent => _save.Data.sfxPercent;
    public int MusicPercent => _save.Data.musicPercent;
    public bool Muted => _save.Data.audioMuted;

    public AudioSettingsService(ISaveService save, IAudioSettings audio)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));
    }

    public void Apply()
    {
        _audio.SfxVolume = SfxPercent / 100f;
        _audio.MusicVolume = MusicPercent / 100f;
        _audio.Muted = Muted;
    }

    public void SetSfxPercent(int percent)
    {
        _save.Data.sfxPercent = ClampPercent(percent);
        _audio.SfxVolume = _save.Data.sfxPercent / 100f;
    }

    public void SetMusicPercent(int percent)
    {
        _save.Data.musicPercent = ClampPercent(percent);
        _audio.MusicVolume = _save.Data.musicPercent / 100f;
    }

    public void SetMuted(bool muted)
    {
        _save.Data.audioMuted = muted;
        _audio.Muted = muted;
    }

    public void Save()
    {
        _save.Save();
    }

    private static int ClampPercent(int percent)
    {
        if (percent < 0)
        {
            return 0;
        }

        return percent > 100 ? 100 : percent;
    }
}

public sealed class SaveDebouncer
{
    private readonly float _delay;
    private bool _dirty;
    private float _lastChange;

    public bool IsDirty => _dirty;

    public SaveDebouncer(float delaySeconds)
    {
        if (float.IsNaN(delaySeconds) || delaySeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(delaySeconds), "The delay must be above zero.");
        }

        _delay = delaySeconds;
    }

    public void MarkDirty(float now)
    {
        _dirty = true;
        _lastChange = now;
    }

    public bool ShouldSave(float now)
    {
        if (!_dirty || now - _lastChange < _delay)
        {
            return false;
        }

        _dirty = false;
        return true;
    }

    public bool Flush()
    {
        bool wasDirty = _dirty;
        _dirty = false;
        return wasDirty;
    }
}