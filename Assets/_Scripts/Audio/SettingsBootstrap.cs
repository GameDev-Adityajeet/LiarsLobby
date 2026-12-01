using UnityEngine;

public class SettingsBootstrap : MonoBehaviour
{
    [SerializeField] private AudioSettingsView view;
    [SerializeField, Min(0.1f)] private float saveDelaySeconds = 0.5f;

    private AudioSettingsService _service;
    private SaveDebouncer _debouncer;
    private IAudioPlayer _audio;

    private void Start()
    {
        if (view == null)
        {
            Debug.LogError("SettingsBootstrap is missing the View reference.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        AudioManager manager = AudioManager.GetOrCreate();
        _audio = manager;

        _service = new AudioSettingsService(save, manager);
        _service.Apply();

        _debouncer = new SaveDebouncer(saveDelaySeconds);

        view.Show(_service.SfxPercent, _service.MusicPercent, _service.Muted);
        view.SfxChanged += OnSfxChanged;
        view.MusicChanged += OnMusicChanged;
        view.MuteToggled += OnMuteToggled;
    }

    private void Update()
    {
        if (_debouncer != null && _debouncer.ShouldSave(Time.unscaledTime))
        {
            _service.Save();
        }
    }

    private void OnDestroy()
    {
        if (view != null)
        {
            view.SfxChanged -= OnSfxChanged;
            view.MusicChanged -= OnMusicChanged;
            view.MuteToggled -= OnMuteToggled;
        }

        if (_debouncer != null && _debouncer.Flush())
        {
            _service.Save();
        }
    }

    private void OnSfxChanged(int percent)
    {
        _service.SetSfxPercent(percent);
        _audio.Play(SoundId.ChipTap);
        _debouncer.MarkDirty(Time.unscaledTime);
    }

    private void OnMusicChanged(int percent)
    {
        _service.SetMusicPercent(percent);
        _debouncer.MarkDirty(Time.unscaledTime);
    }

    private void OnMuteToggled()
    {
        _service.SetMuted(!_service.Muted);
        view.Show(_service.SfxPercent, _service.MusicPercent, _service.Muted);
        _debouncer.MarkDirty(Time.unscaledTime);
    }
}