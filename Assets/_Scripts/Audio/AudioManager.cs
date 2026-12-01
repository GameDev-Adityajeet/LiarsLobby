using UnityEngine;

public class AudioManager : MonoBehaviour, IAudioPlayer, IAudioSettings
{
    private static AudioManager _instance;

    private AudioSource _sfxSource;
    private AudioSource _musicSource;
    private ProceduralClipLibrary _clips;
    private float _sfxVolume = 0.8f;
    private float _musicVolume = 0.35f;
    private bool _muted;
    private MusicId? _currentMusic;

    public float SfxVolume
    {
        get { return _sfxVolume; }
        set { _sfxVolume = Mathf.Clamp01(value); }
    }

    public float MusicVolume
    {
        get { return _musicVolume; }
        set
        {
            _musicVolume = Mathf.Clamp01(value);
            ApplyMusicSettings();
        }
    }

    public bool Muted
    {
        get { return _muted; }
        set
        {
            _muted = value;
            ApplyMusicSettings();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
    }

    public static AudioManager GetOrCreate()
    {
        if (_instance == null)
        {
            GameObject host = new GameObject("AudioManager");
            _instance = host.AddComponent<AudioManager>();
        }

        return _instance;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _clips = new ProceduralClipLibrary();

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;

        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.playOnAwake = false;
        _musicSource.loop = true;

        ApplyMusicSettings();
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }

        if (_clips != null)
        {
            _clips.Dispose();
            _clips = null;
        }
    }

    public void Play(SoundId id)
    {
        if (_muted || _clips == null)
        {
            return;
        }

        _sfxSource.PlayOneShot(_clips.Get(id), _sfxVolume);
    }

    public void PlayMusic(MusicId id)
    {
        if (_clips == null)
        {
            return;
        }

        if (_currentMusic.HasValue && _currentMusic.Value == id && _musicSource.isPlaying)
        {
            return;
        }

        _currentMusic = id;
        _musicSource.clip = _clips.GetMusic(id);
        _musicSource.Play();
    }

    public void StopMusic()
    {
        if (_musicSource == null)
        {
            return;
        }

        _musicSource.Stop();
        _currentMusic = null;
    }

    private void ApplyMusicSettings()
    {
        if (_musicSource == null)
        {
            return;
        }

        _musicSource.volume = _musicVolume;
        _musicSource.mute = _muted;
    }
}