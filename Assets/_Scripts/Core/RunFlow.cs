using System;
using System.Collections.Generic;

public sealed class RunFlow
{
    private readonly IContentRepository<GuardArchetypeSO> _roster;
    private readonly IGuardSelector _selector;
    private readonly ILieLedgerWriter _ledger;
    private readonly int _gatesPerRun;
    private readonly int _maxStrikes;

    public RunSession Current { get; private set; }

    public event Action<RunSession> RunStarted;
    public event Action<RunSession, GuardArchetypeSO> GateStarted;
    public event Action<RunSession, GateSession> GateCompleted;
    public event Action<RunSession> RunCompleted;

    public RunFlow(
        IContentRepository<GuardArchetypeSO> roster,
        IGuardSelector selector,
        ILieLedgerWriter ledger,
        int gatesPerRun,
        int maxStrikes)
    {
        _roster = roster ?? throw new ArgumentNullException(nameof(roster));
        _selector = selector ?? throw new ArgumentNullException(nameof(selector));
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));

        if (gatesPerRun < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(gatesPerRun), "A run needs at least one gate.");
        }

        if (maxStrikes < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxStrikes), "At least one strike must be allowed.");
        }

        _gatesPerRun = gatesPerRun;
        _maxStrikes = maxStrikes;
    }

    public RunSession StartRun()
    {
        IReadOnlyList<GuardArchetypeSO> guards = _selector.Select(_roster.All, _gatesPerRun);

        Current = new RunSession(guards, _maxStrikes);
        _ledger.Reset();

        RunStarted?.Invoke(Current);

        return Current;
    }

    public GuardArchetypeSO BeginNextGate()
    {
        RequireRun();

        GuardArchetypeSO guard = Current.BeginNextGate();
        GateStarted?.Invoke(Current, guard);

        return guard;
    }

    public void CompleteGate(GateSession session)
    {
        RequireRun();

        Current.CompleteGate(session);
        GateCompleted?.Invoke(Current, session);

        if (Current.Status == RunStatus.Completed)
        {
            RunCompleted?.Invoke(Current);
        }
    }

    public void RecordAttempt(GateAttemptOutcome outcome)
    {
        if (outcome == null)
        {
            throw new ArgumentNullException(nameof(outcome));
        }

        RequireRun();

        _ledger.Record(outcome.Record.Claim);
    }

    private void RequireRun()
    {
        if (Current == null)
        {
            throw new InvalidOperationException("Start a run first.");
        }
    }
    
    public void TimeOut(GateSession session)
    {
        RequireRun();

        Current.TimeOut(session);
        GateCompleted?.Invoke(Current, session);
        RunCompleted?.Invoke(Current);
    }
}