using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class EncounterServiceSmokeTest : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private GameBalanceSO balance;

    private sealed class StrictLedger : ILieLedgerReader
    {
        public IReadOnlyList<string> UsedTags { get; } = new List<string> { "contractor" };

        public bool IsClaimUsed(ClaimSO claim)
        {
            return true;
        }

        public bool ContradictsLedger(ClaimSO claim)
        {
            return true;
        }
    }

    [ContextMenu("Run Smoke Test")]
    private void RunSmokeTest()
    {
        GateRules rules = GateRules.FromBalance(balance);
        IGateOutcomeEvaluator evaluator = new GateOutcomeEvaluator(rules);
        SuspicionCalculator calculator = new SuspicionCalculator(SuspicionRuleSet.CreateDefault(balance));
        IJudge judge = new RuleJudge(new CannedReplyProvider());

        EncounterService service = new EncounterService(
            judge, calculator, rules, evaluator, library.Claims, library.Tactics, new NullLieLedger());

        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO helga = library.Guards.Get("g_helga");

        PlayerChoice plumberBribe = new PlayerChoice("claim_plumber", "tactic_bribe");
        PlayerChoice plumberFriendly = new PlayerChoice("claim_plumber", "tactic_friendly");

        // A gate against greedy Gus
        GateSession session = service.StartGate(gus);
        Check("A new gate starts at the guard's base suspicion",
            session.Meter.Value == gus.BaseSuspicion && !session.IsFinished);

        Task<GateAttemptOutcome> first = service.SubmitAsync(session, plumberBribe, "");
        Check("The service answers at once with the rule judge", first.IsCompleted && !first.IsFaulted);

        GateAttemptOutcome firstOutcome = first.Result;
        Check("The outcome came from the rule judge", firstOutcome.JudgeResult.Source == JudgeSource.Rule);
        Check("Plumber + Bribe against Gus lists a weakness hit",
            firstOutcome.Change.Has(SuspicionFactorType.WeaknessHit));
        Check("The session recorded the attempt",
            session.AttemptsUsed == 1 && firstOutcome.Record == session.Attempts[0]);
        Check("The meter moved by the delta",
            session.Meter.Value == Mathf.Clamp(
                gus.BaseSuspicion + firstOutcome.Change.Delta, rules.PassThreshold, rules.CaughtThreshold));
        Check("One bribe leaves the gate in progress", !firstOutcome.Evaluation.IsFinished);

        Task<GateAttemptOutcome> second = service.SubmitAsync(session, plumberBribe, "");
        Check("A second bribe finishes the gate with a pass",
            second.Result.Evaluation.Outcome == GateOutcome.Passed);

        Task<GateAttemptOutcome> afterFinish = service.SubmitAsync(session, plumberBribe, "");
        Check("A finished gate refuses more attempts", Rejected(afterFinish));

        // Bad input
        GateSession fresh = service.StartGate(gus);
        Task<GateAttemptOutcome> badClaim = service.SubmitAsync(fresh, new PlayerChoice("claim_nope", "tactic_bribe"), "");
        Task<GateAttemptOutcome> badTactic = service.SubmitAsync(fresh, new PlayerChoice("claim_plumber", "tactic_nope"), "");

        Check("An unknown claim id is rejected", Rejected(badClaim));
        Check("An unknown tactic id is rejected", Rejected(badTactic));
        Check("Rejected attempts change nothing",
            fresh.AttemptsUsed == 0 && fresh.Meter.Value == gus.BaseSuspicion);

        // A backfire against loyal Helga
        GateSession helgaSession = service.StartGate(helga);
        Task<GateAttemptOutcome> backfire = service.SubmitAsync(helgaSession, plumberBribe, "");
        Check("Bribing loyal Helga lists a resistance hit",
            backfire.Result.Change.Has(SuspicionFactorType.ResistanceHit));
        Check("A resisted approach raises suspicion", helgaSession.Meter.Value > helga.BaseSuspicion);

        Task<GateAttemptOutcome> backfireAgain = service.SubmitAsync(helgaSession, plumberBribe, "");
        Check("Helga catches you after the second attempt: CAUGHT by the guard",
            backfireAgain.Result.Evaluation.Outcome == GateOutcome.Caught
            && backfireAgain.Result.Evaluation.Reason == GateOutcomeReason.GuardDecided);

        // The ledger is read through an interface
        EncounterService strict = new EncounterService(
            judge, calculator, rules, evaluator, library.Claims, library.Tactics, new StrictLedger());
        Task<GateAttemptOutcome> strictTask = strict.SubmitAsync(strict.StartGate(gus), plumberFriendly, "");

        Check("A ledger that says 'claim used' adds the reuse penalty",
            strictTask.Result.Change.Has(SuspicionFactorType.ClaimReused));
        Check("A ledger contradiction adds its penalty",
            strictTask.Result.Change.Has(SuspicionFactorType.LedgerContradiction));

        Task<GateAttemptOutcome> cleanTask = service.SubmitAsync(service.StartGate(gus), plumberFriendly, "");
        Check("The null ledger adds neither penalty",
            !cleanTask.Result.Change.Has(SuspicionFactorType.ClaimReused)
            && !cleanTask.Result.Change.Has(SuspicionFactorType.LedgerContradiction));
        Check("The null ledger has no used tags", new NullLieLedger().UsedTags.Count == 0);

        // Construction and null safety
        Check("A null judge is rejected", Throws<ArgumentNullException>(() =>
            new EncounterService(null, calculator, rules, evaluator, library.Claims, library.Tactics, new NullLieLedger())));
        Check("A missing session is rejected", Rejected(service.SubmitAsync(null, plumberBribe, "")));

        Debug.Log("Encounter service smoke test finished. If you see no red FAIL lines, everything works.");
    }

    private static bool Rejected(Task task)
    {
        return task.IsFaulted && task.Exception != null;
    }

    private static bool Throws<T>(Action action) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            return true;
        }

        return false;
    }

    private static void Check(string label, bool passed)
    {
        if (passed)
        {
            Debug.Log("PASS: " + label);
        }
        else
        {
            Debug.LogError("FAIL: " + label);
        }
    }
}