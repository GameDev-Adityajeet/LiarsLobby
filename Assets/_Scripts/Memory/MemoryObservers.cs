using System;

public sealed class GuardMemoryRecorder : IDisposable
{
    private readonly RunFlow _flow;
    private readonly IGuardMemoryWriter _writer;

    public GuardMemoryRecorder(RunFlow flow, IGuardMemoryWriter writer)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));

        _flow.GateCompleted += OnGateCompleted;
    }

    public void Dispose()
    {
        _flow.GateCompleted -= OnGateCompleted;
    }

    private void OnGateCompleted(RunSession run, GateSession gate)
    {
        _writer.RecordGate(gate);
    }
}

public sealed class GreetingPresenter : IDisposable
{
    private readonly RunFlow _flow;
    private readonly IGreetingProvider _provider;
    private readonly Action<string> _speak;

    public GreetingPresenter(RunFlow flow, IGreetingProvider provider, Action<string> speak)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _speak = speak ?? throw new ArgumentNullException(nameof(speak));

        _flow.GateStarted += OnGateStarted;
    }

    public void Dispose()
    {
        _flow.GateStarted -= OnGateStarted;
    }

    private void OnGateStarted(RunSession run, GuardArchetypeSO guard)
    {
        string greeting = _provider.GetGreeting(guard);

        if (!string.IsNullOrEmpty(greeting))
        {
            _speak(greeting);
        }
    }
}