using System;

public sealed class SecondTickDetector
{
    private int _lastSecond = int.MinValue;

    public bool ShouldTick(float remaining, bool isLow)
    {
        if (float.IsNaN(remaining) || float.IsInfinity(remaining) || remaining <= 0f)
        {
            return false;
        }

        int second = (int)Math.Ceiling(remaining);

        if (!isLow)
        {
            _lastSecond = second;
            return false;
        }

        if (second == _lastSecond)
        {
            return false;
        }

        _lastSecond = second;
        return true;
    }

    public void Reset()
    {
        _lastSecond = int.MinValue;
    }
}

public sealed class GameAudioDirector : IDisposable
{
    private readonly RunFlow _flow;
    private readonly EncounterService _service;
    private readonly ThinkTimer _timer;
    private readonly IAudioPlayer _audio;

    public GameAudioDirector(RunFlow flow, EncounterService service, ThinkTimer timer, IAudioPlayer audio)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));

        _service.AttemptCompleted += OnAttemptCompleted;
        _flow.GateStarted += OnGateStarted;
        _flow.GateCompleted += OnGateCompleted;
        _flow.RunCompleted += OnRunCompleted;
        _timer.Expired += OnTimeExpired;
    }

    public void Dispose()
    {
        _service.AttemptCompleted -= OnAttemptCompleted;
        _flow.GateStarted -= OnGateStarted;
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
            _audio.Play(SoundId.Hooked);
        }
        else if (resisted && !weak)
        {
            _audio.Play(SoundId.Annoyed);
        }
        else
        {
            _audio.Play(SoundId.Blip);
        }
    }

    private void OnGateStarted(RunSession run, GuardArchetypeSO guard)
    {
        _audio.Play(SoundId.GateStart);
    }

    private void OnGateCompleted(RunSession run, GateSession gate)
    {
        if (run.Status == RunStatus.Completed || gate.Evaluation.Reason == GateOutcomeReason.TimedOut)
        {
            return;
        }

        PlayGateSting(gate);
    }

    private void OnRunCompleted(RunSession run)
    {
        if (run.VaultCracked)
        {
            _audio.Play(SoundId.VaultCracked);
            return;
        }

        if (run.EndReason == RunEndReason.OutOfStrikes)
        {
            _audio.Play(SoundId.RunFailed);
            return;
        }

        if (run.EndReason == RunEndReason.AllGatesPlayed && run.FinishedGates.Count > 0)
        {
            PlayGateSting(run.FinishedGates[run.FinishedGates.Count - 1]);
        }
    }

    private void OnTimeExpired()
    {
        _audio.Play(SoundId.TimeUp);
    }

    private void PlayGateSting(GateSession gate)
    {
        _audio.Play(gate.Evaluation.Outcome == GateOutcome.Passed ? SoundId.Pass : SoundId.Caught);
    }
}