using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsView : MonoBehaviour
{
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Button muteButton;
    [SerializeField] private TMP_Text muteLabel;
    [SerializeField] private TMP_Text sfxValueText;
    [SerializeField] private TMP_Text musicValueText;

    public event Action<int> SfxChanged;
    public event Action<int> MusicChanged;
    public event Action MuteToggled;

    private void Awake()
    {
        if (sfxSlider == null || musicSlider == null || muteButton == null
            || muteLabel == null || sfxValueText == null || musicValueText == null)
        {
            Debug.LogError("AudioSettingsView is missing a reference. Check all six slots.", this);
            return;
        }

        ConfigureSlider(sfxSlider);
        ConfigureSlider(musicSlider);

        sfxSlider.onValueChanged.AddListener(OnSfxSlider);
        musicSlider.onValueChanged.AddListener(OnMusicSlider);
        muteButton.onClick.AddListener(OnMuteClicked);
    }

    private void OnDestroy()
    {
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(OnSfxSlider);
        }

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(OnMusicSlider);
        }

        if (muteButton != null)
        {
            muteButton.onClick.RemoveListener(OnMuteClicked);
        }
    }

    public void Show(int sfxPercent, int musicPercent, bool muted)
    {
        if (sfxSlider == null || musicSlider == null || muteLabel == null)
        {
            return;
        }

        sfxSlider.SetValueWithoutNotify(sfxPercent);
        musicSlider.SetValueWithoutNotify(musicPercent);
        sfxValueText.text = sfxPercent + "%";
        musicValueText.text = musicPercent + "%";
        muteLabel.text = muted ? "SOUND: OFF" : "SOUND: ON";
    }

    private static void ConfigureSlider(Slider slider)
    {
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.wholeNumbers = true;
    }

    private void OnSfxSlider(float value)
    {
        int percent = Mathf.RoundToInt(value);
        sfxValueText.text = percent + "%";
        SfxChanged?.Invoke(percent);
    }

    private void OnMusicSlider(float value)
    {
        int percent = Mathf.RoundToInt(value);
        musicValueText.text = percent + "%";
        MusicChanged?.Invoke(percent);
    }

    private void OnMuteClicked()
    {
        MuteToggled?.Invoke();
    }
}