using System;

public sealed class PauseState
{
    public bool IsPaused { get; private set; }

    public event Action<bool> Changed;

    public bool Pause()
    {
        if (IsPaused)
        {
            return false;
        }

        IsPaused = true;
        Changed?.Invoke(true);
        return true;
    }

    public bool Resume()
    {
        if (!IsPaused)
        {
            return false;
        }

        IsPaused = false;
        Changed?.Invoke(false);
        return true;
    }
}

public sealed class QuitConfirm
{
    private readonly float _window;
    private bool _asked;
    private float _askedAt;

    public QuitConfirm(float windowSeconds)
    {
        if (float.IsNaN(windowSeconds) || windowSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(windowSeconds), "The window must be above zero.");
        }

        _window = windowSeconds;
    }

    public bool IsAsking(float now)
    {
        return _asked && now - _askedAt <= _window;
    }

    public bool Press(float now)
    {
        if (IsAsking(now))
        {
            _asked = false;
            return true;
        }

        _asked = true;
        _askedAt = now;
        return false;
    }

    public void Reset()
    {
        _asked = false;
    }
}