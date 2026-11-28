using System;

public sealed class RunRewardGranter : IDisposable
{
    private readonly RunFlow _flow;
    private readonly IRunRewardCalculator _rewards;
    private readonly IProgressWriter _progress;
    private RunSession _lastGranted;

    public RunRewardGranter(RunFlow flow, IRunRewardCalculator rewards, IProgressWriter progress)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
        _progress = progress ?? throw new ArgumentNullException(nameof(progress));

        _flow.RunCompleted += OnRunCompleted;
    }

    public void Dispose()
    {
        _flow.RunCompleted -= OnRunCompleted;
    }

    private void OnRunCompleted(RunSession run)
    {
        if (run == null || run == _lastGranted)
        {
            return;
        }

        _lastGranted = run;
        _progress.RecordRun(run, _rewards.Calculate(run));
    }
}