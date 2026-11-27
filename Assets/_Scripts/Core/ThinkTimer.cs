using System;

public sealed class ThinkTimer : IThinkTimerReader
{
    public float Duration { get; }
    public float WarningSeconds { get; }
    public float Remaining { get; private set; }

    public bool IsExpired => Remaining <= 0f;
    public bool IsLow => !IsExpired && Remaining <= WarningSeconds;
    public float Normalized => Remaining / Duration;

    public event Action Expired;

    public ThinkTimer(float duration, float warningSeconds)
    {
        if (!float.IsFinite(duration) || duration <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "The duration must be above zero.");
        }

        Duration = duration;
        WarningSeconds = float.IsFinite(warningSeconds) ? Math.Max(0f, warningSeconds) : 0f;
        Remaining = duration;
    }

    public void Tick(float deltaSeconds)
    {
        if (IsExpired || !float.IsFinite(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        Remaining = Math.Max(0f, Remaining - deltaSeconds);

        if (IsExpired)
        {
            Expired?.Invoke();
        }
    }

    public void Reset()
    {
        Remaining = Duration;
    }
}