using System;

public sealed class DailyRunTracker : IDisposable
{
    private readonly RunFlow _flow;
    private readonly DailyService _daily;
    private bool _handled;

    public event Action<DailyCompletion> Completed;

    public DailyRunTracker(RunFlow flow, DailyService daily)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _daily = daily ?? throw new ArgumentNullException(nameof(daily));

        _flow.RunCompleted += OnRunCompleted;
    }

    public void Dispose()
    {
        _flow.RunCompleted -= OnRunCompleted;
    }

    private void OnRunCompleted(RunSession run)
    {
        if (_handled || run == null)
        {
            return;
        }

        _handled = true;

        DailyCompletion completion = _daily.Complete(run);

        if (completion != null)
        {
            Completed?.Invoke(completion);
        }
    }
}

public sealed class SceneRunRequest
{
    private static bool _dailyRequested;

    public void RequestDaily()
    {
        _dailyRequested = true;
    }

    public bool TakeDaily()
    {
        bool requested = _dailyRequested;
        _dailyRequested = false;
        return requested;
    }
}