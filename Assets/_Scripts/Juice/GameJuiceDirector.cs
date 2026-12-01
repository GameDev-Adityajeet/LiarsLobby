using System;

public interface IJuiceSink
{
    void Play(JuiceEvent juiceEvent);
}

public sealed class GameJuiceDirector : IDisposable
{
    private readonly RunFlow _flow;
    private readonly EncounterService _service;
    private readonly ThinkTimer _timer;
    private readonly IJuiceSink _sink;

    public GameJuiceDirector(RunFlow flow, EncounterService service, ThinkTimer timer, IJuiceSink sink)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        _sink = sink ?? throw new ArgumentNullException(nameof(sink));

        _service.AttemptCompleted += OnAttemptCompleted;
        _flow.GateCompleted += OnGateCompleted;
        _flow.RunCompleted += OnRunCompleted;
        _timer.Expired += OnTimeExpired;
    }

    public void Dispose()
    {
        _service.AttemptCompleted -= OnAttemptCompleted;
        _flow.GateCompleted -= OnGateCompleted;
        _flow.RunCompleted -= OnRunCompleted;
        _timer.Expired -= OnTimeExpired;
    }

    private void OnAttemptCompleted(GateAttemptOutcome outcome)
    {
        bool weak = outcome.Change.Has(SuspicionFactorType.WeaknessHit);
        bool resisted = outcome.Change.Has(SuspicionFactorType.ResistanceHit);

        if (weak && !resisted)
        {
            _sink.Play(JuiceEvent.Hooked);
        }
        else if (resisted && !weak)
        {
            _sink.Play(JuiceEvent.Annoyed);
        }
    }

    private void OnGateCompleted(RunSession run, GateSession gate)
    {
        if (run.Status == RunStatus.Completed || gate.Evaluation.Reason == GateOutcomeReason.TimedOut)
        {
            return;
        }

        PlayGateResult(gate);
    }

    private void OnRunCompleted(RunSession run)
    {
        if (run.VaultCracked)
        {
            _sink.Play(JuiceEvent.VaultCracked);
            return;
        }

        if (run.EndReason == RunEndReason.OutOfStrikes)
        {
            _sink.Play(JuiceEvent.Caught);
            return;
        }

        if (run.EndReason == RunEndReason.AllGatesPlayed && run.FinishedGates.Count > 0)
        {
            PlayGateResult(run.FinishedGates[run.FinishedGates.Count - 1]);
        }
    }

    private void OnTimeExpired()
    {
        _sink.Play(JuiceEvent.TimeUp);
    }

    private void PlayGateResult(GateSession gate)
    {
        _sink.Play(gate.Evaluation.Outcome == GateOutcome.Passed ? JuiceEvent.Passed : JuiceEvent.Caught);
    }
}