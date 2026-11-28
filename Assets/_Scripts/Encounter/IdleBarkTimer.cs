using System;

public sealed class IdleBarkTimer
{
    public float Interval { get; }
    public float Elapsed { get; private set; }

    public IdleBarkTimer(float interval)
    {
        if (float.IsNaN(interval) || float.IsInfinity(interval) || interval <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), "The interval must be above zero.");
        }

        Interval = interval;
    }

    public bool Tick(float deltaSeconds)
    {
        if (float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds) || deltaSeconds <= 0f)
        {
            return false;
        }

        Elapsed += deltaSeconds;

        if (Elapsed < Interval)
        {
            return false;
        }

        Elapsed = 0f;
        return true;
    }

    public void Reset()
    {
        Elapsed = 0f;
    }
}