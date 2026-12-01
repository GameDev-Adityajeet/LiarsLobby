using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private SoundId sound = SoundId.ButtonClick;

    private Button _button;
    private IAudioPlayer _audio;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }
    }

    private void OnClicked()
    {
        if (_audio == null)
        {
            _audio = AudioManager.GetOrCreate();
        }

        _audio.Play(sound);
    }
}