using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    private const string LobbySceneName = "Lobby";

    [SerializeField] private EncounterController encounter;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private TMP_Text soundLabel;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text quitLabel;
    [SerializeField, Min(1f)] private float quitConfirmSeconds = 3f;

    private readonly PauseState _state = new PauseState();
    private QuitConfirm _quit;
    private AudioSettingsService _audio;
    private bool _ready;

    private void Awake()
    {
        if (encounter == null || pausePanel == null || pauseButton == null || resumeButton == null
            || soundButton == null || soundLabel == null || quitButton == null || quitLabel == null)
        {
            Debug.LogError("PauseController is missing a reference. Check all eight slots.", this);
            return;
        }

        _quit = new QuitConfirm(quitConfirmSeconds);

        pauseButton.onClick.AddListener(OnPauseClicked);
        resumeButton.onClick.AddListener(OnResumeClicked);
        soundButton.onClick.AddListener(OnSoundClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        pausePanel.SetActive(false);
        _ready = true;
    }

    private void Start()
    {
        if (!_ready)
        {
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        _audio = new AudioSettingsService(save, AudioManager.GetOrCreate());
        _audio.Apply();
        RefreshSound();
    }

    private void OnDestroy()
    {
        if (!_ready)
        {
            return;
        }

        pauseButton.onClick.RemoveListener(OnPauseClicked);
        resumeButton.onClick.RemoveListener(OnResumeClicked);
        soundButton.onClick.RemoveListener(OnSoundClicked);
        quitButton.onClick.RemoveListener(OnQuitClicked);
    }

    private void OnDisable()
    {
        if (_ready && encounter != null)
        {
            encounter.IsPaused = false;
        }
    }

    private void Update()
    {
        if (_ready && _state.IsPaused)
        {
            RefreshQuit();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!_ready || hasFocus || Application.isEditor)
        {
            return;
        }

        if (!_state.IsPaused && encounter.IsAwaitingInput)
        {
            Pause();
        }
    }

    private void OnPauseClicked()
    {
        Pause();
    }

    private void OnResumeClicked()
    {
        if (_state.Resume())
        {
            encounter.IsPaused = false;
            pausePanel.SetActive(false);
        }
    }

    private void OnSoundClicked()
    {
        if (_audio == null)
        {
            return;
        }

        _audio.SetMuted(!_audio.Muted);
        _audio.Save();
        RefreshSound();
    }

    private void OnQuitClicked()
    {
        if (!_quit.Press(Time.unscaledTime))
        {
            RefreshQuit();
            return;
        }

        encounter.IsPaused = false;

        if (!Application.CanStreamedLevelBeLoaded(LobbySceneName))
        {
            Debug.LogError("Scene '" + LobbySceneName + "' is not in the Build Profiles scene list.", this);
            return;
        }

        SceneManager.LoadScene(LobbySceneName);
    }

    private void Pause()
    {
        if (_state.Pause())
        {
            encounter.IsPaused = true;
            _quit.Reset();
            RefreshQuit();
            pausePanel.SetActive(true);
        }
    }

    private void RefreshSound()
    {
        soundLabel.text = _audio != null && _audio.Muted ? "SOUND: OFF" : "SOUND: ON";
    }

    private void RefreshQuit()
    {
        quitLabel.text = _quit.IsAsking(Time.unscaledTime) ? "TAP AGAIN TO QUIT" : "QUIT TO LOBBY";
    }
}