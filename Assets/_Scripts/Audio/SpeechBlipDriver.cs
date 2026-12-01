using TMPro;
using UnityEngine;

public class SpeechBlipDriver : MonoBehaviour
{
    [SerializeField] private GuardView guardView;
    [SerializeField] private SpeechBubbleView bubble;
    [SerializeField] private TMP_Text speechText;
    [SerializeField, Min(1)] private int charactersPerBlip = 2;

    private BlipPacer _pacer;
    private VoiceCatalog _voices;
    private IVoicePlayer _player;
    private int _count;

    private void Awake()
    {
        if (guardView == null || bubble == null || speechText == null)
        {
            Debug.LogError("SpeechBlipDriver is missing a reference. Check Guard View, Bubble and Speech Text.", this);
            return;
        }

        _pacer = new BlipPacer(charactersPerBlip);
        _voices = VoiceCatalog.CreateDefault();
    }

    private void Update()
    {
        if (_pacer == null)
        {
            return;
        }

        if (!_pacer.ShouldBlip(speechText.maxVisibleCharacters, bubble.IsTyping))
        {
            return;
        }

        if (_player == null)
        {
            _player = VoiceBlipPlayer.GetOrCreate();
        }

        string guardId = guardView.Guard != null ? guardView.Guard.Id : null;
        _player.PlayVoice(_voices.Get(guardId), _count);
        _count++;
    }
}