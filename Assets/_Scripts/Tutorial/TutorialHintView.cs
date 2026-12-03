using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class TutorialHintView : MonoBehaviour, IHintSink
{
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Button dismissButton;
    [SerializeField] private Button skipButton;
    [SerializeField, Min(1f)] private float visibleSeconds = 8f;
    [SerializeField, Min(0.05f)] private float fadeSeconds = 0.25f;

    private CanvasGroup _group;
    private float _remaining;
    private float _fade;

    public event Action SkipRequested;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();

        if (hintText == null || dismissButton == null || skipButton == null)
        {
            Debug.LogError("TutorialHintView is missing a reference. Check Hint Text, Dismiss Button and Skip Button.", this);
            return;
        }

        dismissButton.onClick.AddListener(OnDismissClicked);
        skipButton.onClick.AddListener(OnSkipClicked);

        _group.alpha = 0f;
        _group.blocksRaycasts = false;
        _group.interactable = false;
    }

    private void OnDestroy()
    {
        if (dismissButton != null)
        {
            dismissButton.onClick.RemoveListener(OnDismissClicked);
        }

        if (skipButton != null)
        {
            skipButton.onClick.RemoveListener(OnSkipClicked);
        }
    }

    public void ShowHint(string text)
    {
        if (hintText == null)
        {
            return;
        }

        hintText.text = text ?? string.Empty;
        _remaining = visibleSeconds;
    }

    public void ClearHint()
    {
        _remaining = 0f;
    }

    private void Update()
    {
        if (_group == null || hintText == null)
        {
            return;
        }

        float target = _remaining > 0f ? 1f : 0f;
        _remaining = Mathf.Max(0f, _remaining - Time.unscaledDeltaTime);
        _fade = Mathf.MoveTowards(_fade, target, Time.unscaledDeltaTime / fadeSeconds);

        _group.alpha = _fade;
        _group.blocksRaycasts = _fade > 0.01f;
        _group.interactable = _fade > 0.01f;
    }

    private void OnDismissClicked()
    {
        _remaining = 0f;
    }

    private void OnSkipClicked()
    {
        _remaining = 0f;
        SkipRequested?.Invoke();
    }
}