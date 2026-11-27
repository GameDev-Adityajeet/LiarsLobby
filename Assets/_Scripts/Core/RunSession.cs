using System;
using System.Collections.Generic;

public sealed class RunSession
{
    private readonly List<GuardArchetypeSO> _guards;
    private readonly List<GateSession> _finishedGates = new List<GateSession>();
    private readonly StrikeCounter _strikes;
    private int _startedGates;

    public IReadOnlyList<GuardArchetypeSO> Guards => _guards;
    public IReadOnlyList<GateSession> FinishedGates => _finishedGates;
    public IStrikeSource Strikes => _strikes;
    public RunStatus Status { get; private set; } = RunStatus.NotStarted;
    public RunEndReason EndReason { get; private set; } = RunEndReason.None;

    public int GateCount => _guards.Count;
    public int CurrentGateNumber => _startedGates;
    public bool IsGateInProgress => _startedGates > _finishedGates.Count;
    public GuardArchetypeSO CurrentGuard => IsGateInProgress ? _guards[_startedGates - 1] : null;

    public bool CanBeginNextGate =>
        Status != RunStatus.Completed && !IsGateInProgress && _startedGates < _guards.Count;

    public int PassedCount => CountOutcome(GateOutcome.Passed);
    public int CaughtCount => CountOutcome(GateOutcome.Caught);

    public RunSession(IReadOnlyList<GuardArchetypeSO> guards, int maxStrikes)
    {
        if (guards == null)
        {
            throw new ArgumentNullException(nameof(guards));
        }

        if (guards.Count == 0)
        {
            throw new ArgumentException("A run needs at least one guard.", nameof(guards));
        }

        _guards = new List<GuardArchetypeSO>(guards);

        foreach (GuardArchetypeSO guard in _guards)
        {
            if (guard == null)
            {
                throw new ArgumentException("A run cannot contain an empty guard slot.", nameof(guards));
            }
        }

        _strikes = new StrikeCounter(maxStrikes);
    }

    public GuardArchetypeSO BeginNextGate()
    {
        if (Status == RunStatus.Completed)
        {
            throw new InvalidOperationException("This run is already over.");
        }

        if (IsGateInProgress)
        {
            throw new InvalidOperationException("Finish the current gate before starting the next one.");
        }

        GuardArchetypeSO guard = _guards[_startedGates];
        _startedGates++;
        Status = RunStatus.InProgress;

        return guard;
    }

    public void CompleteGate(GateSession session)
    {
        if (session == null)
        {
            throw new ArgumentNullException(nameof(session));
        }

        if (!IsGateInProgress)
        {
            throw new InvalidOperationException("No gate is in progress.");
        }

        if (!session.IsFinished)
        {
            throw new ArgumentException("That gate is not finished yet.", nameof(session));
        }

        if (session.Guard != CurrentGuard)
        {
            throw new ArgumentException("That gate belongs to a different guard.", nameof(session));
        }

        _finishedGates.Add(session);

        if (session.Evaluation.Outcome == GateOutcome.Caught)
        {
            _strikes.AddStrike();
        }

        if (_strikes.IsOut)
        {
            End(RunEndReason.OutOfStrikes);
        }
        else if (_finishedGates.Count == _guards.Count)
        {
            End(RunEndReason.AllGatesPlayed);
        }
    }

    private void End(RunEndReason reason)
    {
        Status = RunStatus.Completed;
        EndReason = reason;
    }

    private int CountOutcome(GateOutcome outcome)
    {
        int count = 0;

        foreach (GateSession gate in _finishedGates)
        {
            if (gate.Evaluation.Outcome == outcome)
            {
                count++;
            }
        }

        return count;
    }
    
    public void TimeOut(GateSession session)
    {
        if (session == null)
        {
            throw new ArgumentNullException(nameof(session));
        }

        if (Status == RunStatus.Completed)
        {
            throw new InvalidOperationException("This run is already over.");
        }

        if (!IsGateInProgress)
        {
            throw new InvalidOperationException("No gate is in progress.");
        }

        if (session.Guard != CurrentGuard)
        {
            throw new ArgumentException("That gate belongs to a different guard.", nameof(session));
        }

        if (session.IsFinished)
        {
            throw new ArgumentException("That gate already finished, so it cannot time out.", nameof(session));
        }

        session.Forfeit();
        _finishedGates.Add(session);
        _strikes.AddStrike();

        End(RunEndReason.TimeUp);
    }
    
    public bool VaultCracked => Status == RunStatus.Completed && EndReason == RunEndReason.AllGatesPlayed && PassedCount == _guards.Count;
}