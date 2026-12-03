using System;
using System.Collections.Generic;

public interface IHintSink
{
    void ShowHint(string text);
    void ClearHint();
}

public sealed class FixedGuardSelector : IGuardSelector
{
    private readonly IReadOnlyList<string> _ids;
    private readonly IGuardSelector _fallback;

    public FixedGuardSelector(IReadOnlyList<string> ids, IGuardSelector fallback)
    {
        _ids = ids ?? throw new ArgumentNullException(nameof(ids));
        _fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
    }

    public IReadOnlyList<GuardArchetypeSO> Select(IReadOnlyList<GuardArchetypeSO> roster, int count)
    {
        if (roster == null)
        {
            throw new ArgumentNullException(nameof(roster));
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "The count cannot be negative.");
        }

        List<GuardArchetypeSO> result = new List<GuardArchetypeSO>();

        foreach (string id in _ids)
        {
            if (result.Count >= count)
            {
                break;
            }

            GuardArchetypeSO match = Find(roster, id);

            if (match != null && !result.Contains(match))
            {
                result.Add(match);
            }
        }

        if (result.Count == 0)
        {
            return _fallback.Select(roster, count);
        }

        return result;
    }

    private static GuardArchetypeSO Find(IReadOnlyList<GuardArchetypeSO> roster, string id)
    {
        foreach (GuardArchetypeSO guard in roster)
        {
            if (guard != null && guard.Id == id)
            {
                return guard;
            }
        }

        return null;
    }
}

public static class TutorialScript
{
    public static string Intro(string guardId, int gateNumber)
    {
        if (guardId == "g_gus" && gateNumber == 1)
        {
            return "Gate 1: Gus keeps eyeing a coin. Every guard hides a weakness, and their tell gives it away. "
                + "Pick a CLAIM, then a TACTIC, then press LIE!";
        }

        if (guardId == "g_marcus")
        {
            return "Marcus is paranoid and twitchy. Plain, believable claims work best on him. "
                + "And don't change your story, he notices.";
        }

        return "Pick a claim, then a tactic, then press LIE!";
    }

    public static string AfterAttempt(GateAttemptOutcome outcome)
    {
        if (outcome == null)
        {
            throw new ArgumentNullException(nameof(outcome));
        }

        bool weak = outcome.Change.Has(SuspicionFactorType.WeaknessHit);
        bool resisted = outcome.Change.Has(SuspicionFactorType.ResistanceHit);

        if (weak && !resisted)
        {
            return "Hooked! You hit his weakness, so suspicion dropped a lot. Reach 0 and you pass.";
        }

        if (resisted && !weak)
        {
            return "Ouch. That hit a resistance and raised his suspicion. Try something different.";
        }

        return "Not bad. Watch the suspicion meter. You get two attempts per guard.";
    }

    public static string AfterGate(GateSession gate)
    {
        if (gate == null)
        {
            throw new ArgumentNullException(nameof(gate));
        }

        if (gate.Evaluation.Outcome == GateOutcome.Passed)
        {
            return "He bought it! Guards remember what you tell them, so next time he may bring it up.";
        }

        return "Caught! That's a strike, and three strikes end a run. Your Case Files record what you learned.";
    }

    public static string RunComplete()
    {
        return "Tutorial complete! Spend Favors in the Store, study your Case Files, and try the Daily Lobby.";
    }
}

public sealed class TutorialDirector : IDisposable
{
    private readonly RunFlow _flow;
    private readonly EncounterService _service;
    private readonly ISaveService _save;
    private readonly IHintSink _sink;

    public bool IsActive { get; private set; } = true;

    public TutorialDirector(RunFlow flow, EncounterService service, ISaveService save, IHintSink sink)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _sink = sink ?? throw new ArgumentNullException(nameof(sink));

        _flow.GateStarted += OnGateStarted;
        _flow.GateCompleted += OnGateCompleted;
        _flow.RunCompleted += OnRunCompleted;
        _service.AttemptCompleted += OnAttemptCompleted;
    }

    public void Dispose()
    {
        _flow.GateStarted -= OnGateStarted;
        _flow.GateCompleted -= OnGateCompleted;
        _flow.RunCompleted -= OnRunCompleted;
        _service.AttemptCompleted -= OnAttemptCompleted;
    }

    public void Skip()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        MarkDone();
        _sink.ClearHint();
    }

    private void OnGateStarted(RunSession run, GuardArchetypeSO guard)
    {
        if (IsActive)
        {
            _sink.ShowHint(TutorialScript.Intro(guard.Id, run.CurrentGateNumber));
        }
    }

    private void OnAttemptCompleted(GateAttemptOutcome outcome)
    {
        if (IsActive && !outcome.Evaluation.IsFinished)
        {
            _sink.ShowHint(TutorialScript.AfterAttempt(outcome));
        }
    }

    private void OnGateCompleted(RunSession run, GateSession gate)
    {
        if (IsActive && run.Status != RunStatus.Completed)
        {
            _sink.ShowHint(TutorialScript.AfterGate(gate));
        }
    }

    private void OnRunCompleted(RunSession run)
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        MarkDone();
        _sink.ShowHint(TutorialScript.RunComplete());
    }

    private void MarkDone()
    {
        _save.Data.tutorialDone = true;
        _save.Save();
    }
}