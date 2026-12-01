public interface IAudioPlayer
{
    void Play(SoundId id);
    void PlayMusic(MusicId id);
    void StopMusic();
}

public interface IAudioSettings
{
    float SfxVolume { get; set; }
    float MusicVolume { get; set; }
    bool Muted { get; set; }
}