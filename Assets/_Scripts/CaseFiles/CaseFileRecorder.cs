using System;

public sealed class CaseFileRecorder : IDisposable
{
    private readonly RunFlow _flow;
    private readonly ICaseFileWriter _writer;

    public CaseFileRecorder(RunFlow flow, ICaseFileWriter writer)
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