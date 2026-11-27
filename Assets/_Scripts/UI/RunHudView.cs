using TMPro;
using UnityEngine;

public class RunHudView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text gateLabelText;
    [SerializeField] private TMP_Text strikesText;

    [Header("Strike colors")]
    [SerializeField] private Color noStrikesColor = new Color32(0xA3, 0x9F, 0xB5, 0xFF);
    [SerializeField] private Color maxStrikesColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);

    private IStrikeSource _strikes;

    private void Awake()
    {
        if (gateLabelText == null || strikesText == null)
        {
            Debug.LogError("RunHudView is missing a reference. Check Gate Label Text and Strikes Text.", this);
        }
    }

    private void OnDestroy()
    {
        Unbind();
    }

    public void ShowGate(int current, int total)
    {
        if (gateLabelText == null)
        {
            return;
        }

        gateLabelText.text = "Gate " + current + "/" + total;
    }

    public void BindStrikes(IStrikeSource strikes)
    {
        Unbind();

        _strikes = strikes;

        if (_strikes != null)
        {
            _strikes.Changed += OnStrikesChanged;
        }

        RenderStrikes();
    }

    private void Unbind()
    {
        if (_strikes != null)
        {
            _strikes.Changed -= OnStrikesChanged;
            _strikes = null;
        }
    }

    private void OnStrikesChanged(int count)
    {
        RenderStrikes();
    }

    private void RenderStrikes()
    {
        if (strikesText == null)
        {
            return;
        }

        if (_strikes == null)
        {
            strikesText.text = string.Empty;
            return;
        }

        strikesText.text = "Strikes " + _strikes.Count + "/" + _strikes.Max;
        strikesText.color = Color.Lerp(noStrikesColor, maxStrikesColor, (float)_strikes.Count / _strikes.Max);
    }
    
    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Color timerNormalColor = new Color32(0xF5, 0xF0, 0xE6, 0xFF);
    [SerializeField] private Color timerLowColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);

    private IThinkTimerReader _timer;
    private string _shownTimerText;
    private bool _shownLow;

    private void Update()
    {
        RenderTimer();
    }

    public void BindTimer(IThinkTimerReader timer)
    {
        _timer = timer;
        _shownTimerText = null;
        RenderTimer();
    }

    private void RenderTimer()
    {
        if (timerText == null || _timer == null)
        {
            return;
        }

        string text = TimerFormatter.Format(_timer.Remaining);
        bool low = _timer.IsLow || _timer.IsExpired;

        if (text == _shownTimerText && low == _shownLow)
        {
            return;
        }

        _shownTimerText = text;
        _shownLow = low;

        timerText.text = text;
        timerText.color = low ? timerLowColor : timerNormalColor;
    }
}