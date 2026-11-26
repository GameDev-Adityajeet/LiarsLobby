using System.Collections;
using TMPro;
using UnityEngine;

public class SpeechBubbleView : MonoBehaviour
{
    private const int AllCharacters = 99999;

    [SerializeField] private TMP_Text text;
    [SerializeField, Min(1f)] private float charactersPerSecond = 60f;

    private Coroutine _typing;

    public string CurrentLine { get; private set; } = string.Empty;
    public bool IsTyping => _typing != null;

    private void Reset()
    {
        text = GetComponentInChildren<TMP_Text>();
    }

    private void Awake()
    {
        if (text == null)
        {
            Debug.LogError("SpeechBubbleView needs a Text reference.", this);
        }
    }

    private void OnDisable()
    {
        _typing = null;

        if (text != null)
        {
            text.maxVisibleCharacters = AllCharacters;
        }
    }

    public void Show(string line)
    {
        if (text == null)
        {
            return;
        }

        StopTyping();

        CurrentLine = line ?? string.Empty;
        text.text = CurrentLine;

        if (!isActiveAndEnabled || CurrentLine.Length == 0)
        {
            text.maxVisibleCharacters = AllCharacters;
            return;
        }

        text.maxVisibleCharacters = 0;
        _typing = StartCoroutine(TypeRoutine());
    }

    public void SkipTyping()
    {
        if (text == null)
        {
            return;
        }

        StopTyping();
        text.maxVisibleCharacters = AllCharacters;
    }

    private void StopTyping()
    {
        if (_typing != null)
        {
            StopCoroutine(_typing);
            _typing = null;
        }
    }

    private IEnumerator TypeRoutine()
    {
        text.ForceMeshUpdate();

        int total = text.textInfo.characterCount;
        float elapsed = 0f;
        int visible = 0;

        while (visible < total)
        {
            elapsed += Time.unscaledDeltaTime;
            visible = Mathf.Min(total, Mathf.FloorToInt(elapsed * charactersPerSecond));
            text.maxVisibleCharacters = visible;
            yield return null;
        }

        text.maxVisibleCharacters = AllCharacters;
        _typing = null;
    }
}