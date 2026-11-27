using System;
using System.Collections.Generic;
using UnityEngine;

public class ResultsSmokeTest : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private GameBalanceSO balance;

    private EncounterService _plain;
    private RunRewardCalculator _calculator;
    private RunSession _vault;
    private RunSession _mixed;
    private RunSession _busted;
    private RunSession _timeUp;

    [ContextMenu("Run Smoke Test")]
    private void RunSmokeTest()
    {
        _plain = CreateService(new NullLieLedger());
        _calculator = new RunRewardCalculator(10, 10, 15, 20);

        BuildRuns();

        TestBalance();
        TestDescribers();
        TestRewards();
        TestRecaps();

        Debug.Log("Results smoke test finished. If you see no red FAIL lines, everything works.");
    }

    private void BuildRuns()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO vince = library.Guards.Get("g_vince");
        GuardArchetypeSO helga = library.Guards.Get("g_helga");

        _vault = PlayRun(3,
            (gus, "claim_plumber", "tactic_bribe"),
            (vince, "claim_plumber", "tactic_friendly"));

        _mixed = PlayRun(3,
            (gus, "claim_plumber", "tactic_bribe"),
            (helga, "claim_plumber", "tactic_bribe"));

        _busted = PlayRun(3,
            (helga, "claim_plumber", "tactic_bribe"),
            (helga, "claim_plumber", "tactic_bribe"),
            (helga, "claim_plumber", "tactic_bribe"),
            (gus, "claim_plumber", "tactic_bribe"));

        _timeUp = new RunSession(new List<GuardArchetypeSO> { gus, vince }, 3);
        _timeUp.BeginNextGate();
        _timeUp.CompleteGate(PlayToEnd(_plain, gus, "claim_plumber", "tactic_bribe"));
        _timeUp.BeginNextGate();
        _timeUp.TimeOut(_plain.StartGate(vince));
    }

    private void TestBalance()
    {
        Check("The balance asset has the default reward numbers",
            balance.RepPerPass == 10 && balance.FavorsPerPass == 10
            && balance.VaultBonusRep == 15 && balance.VaultBonusFavors == 20);
    }

    private void TestDescribers()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO vince = library.Guards.Get("g_vince");
        GuardArchetypeSO helga = library.Guards.Get("g_helga");
        GuardArchetypeSO nina = library.Guards.Get("g_nina");

        GateSession gusPass = PlayToEnd(_plain, gus, "claim_plumber", "tactic_bribe");
        GateSession vincePass = PlayToEnd(_plain, vince, "claim_plumber", "tactic_friendly");
        GateSession helgaCaught = PlayToEnd(_plain, helga, "claim_plumber", "tactic_bribe");

        Check("A pass that hit a weakness says they found the weak spot",
            Reason(gusPass) == "found their weak spot");

        Check("A pass with no weakness hit says the story held up",
            Reason(vincePass) == "story held up");

        Check("A caught gate with a resisted approach says they hit a nerve",
            Reason(helgaCaught) == "hit a nerve");

        LieLedger reuseLedger = new LieLedger();
        EncounterService reuseService = CreateService(reuseLedger);
        reuseService.AttemptCompleted += outcome => reuseLedger.Record(outcome.Record.Claim);

        GateSession reused = PlayToEnd(reuseService, nina, "claim_delivery", "tactic_bribe");
        Check("A caught gate that reused a claim names it",
            Reason(reused) == "reused \"delivery\"");

        LieLedger switchLedger = new LieLedger();
        EncounterService switchService = CreateService(switchLedger);
        switchService.AttemptCompleted += outcome => switchLedger.Record(outcome.Record.Claim);

        GateSession switched = PlayChoices(switchService, gus,
            ("claim_plumber", "tactic_friendly"),
            ("claim_inspector", "tactic_threaten"));

        Check("A caught gate after changing story says so",
            Reason(switched) == "changed your story");

        Check("The memory line lists both claims in order",
            Memory(switched) == "Gus: you said plumber, then inspector.");

        LieLedger singleLedger = new LieLedger();
        singleLedger.Record(library.Claims.Get("claim_inspector"));
        singleLedger.Record(library.Claims.Get("claim_plumber"));

        GateSession single = PlayChoices(CreateService(singleLedger), gus,
            ("claim_inspector", "tactic_confuse"));

        Check("A gate caught in one attempt reads you said one claim",
            single.IsFinished && Memory(single) == "Gus: you said inspector.");

        Check("The one-attempt gate was caught because the meter filled",
            single.Evaluation.Reason == GateOutcomeReason.MeterFilled
            && Reason(single) == "changed your story");

        GateSession timedOut = _plain.StartGate(gus);
        timedOut.Forfeit();

        Check("A timed-out gate says you ran out of time", Reason(timedOut) == "ran out of time");

        Check("A gate where you never spoke says so", Memory(timedOut) == "Gus: you never said a word.");

        Check("A pass memory line says the claim was said twice",
            Memory(gusPass) == "Gus: you said plumber twice.");

        Check("An unfinished gate has no reason yet",
            Throws<ArgumentException>(() => GateReasonDescriber.Describe(_plain.StartGate(gus))));

        Check("Null gates are rejected",
            Throws<ArgumentNullException>(() => GateReasonDescriber.Describe(null))
            && Throws<ArgumentNullException>(() => GateMemoryDescriber.Describe(null)));
    }

    private void TestRewards()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO vince = library.Guards.Get("g_vince");

        RunReward vault = _calculator.Calculate(_vault);
        Check("A vault run pays per pass plus the vault bonus",
            vault.Rep == 35 && vault.Favors == 40 && vault.VaultBonus && _vault.VaultCracked);

        RunReward mixed = _calculator.Calculate(_mixed);
        Check("A mixed run pays per pass with no vault bonus",
            mixed.Rep == 10 && mixed.Favors == 10 && !mixed.VaultBonus && !_mixed.VaultCracked);

        RunReward busted = _calculator.Calculate(_busted);
        Check("A run with no passes pays nothing",
            busted.Rep == 0 && busted.Favors == 0 && !_busted.VaultCracked);

        RunReward timeUp = _calculator.Calculate(_timeUp);
        Check("A time-up run still pays for the gates that were passed",
            timeUp.Rep == 10 && timeUp.Favors == 10 && !_timeUp.VaultCracked);

        RunSession unfinished = new RunSession(new List<GuardArchetypeSO> { gus, vince }, 3);
        unfinished.BeginNextGate();
        Check("An unfinished run cannot be paid",
            Throws<InvalidOperationException>(() => _calculator.Calculate(unfinished)));

        Check("A null run is rejected for payment",
            Throws<ArgumentNullException>(() => _calculator.Calculate(null)));

        Check("Negative reward numbers are rejected",
            Throws<ArgumentOutOfRangeException>(() => new RunRewardCalculator(-1, 0, 0, 0))
            && Throws<ArgumentOutOfRangeException>(() => new RunRewardCalculator(0, -1, 0, 0))
            && Throws<ArgumentOutOfRangeException>(() => new RunRewardCalculator(0, 0, -1, 0))
            && Throws<ArgumentOutOfRangeException>(() => new RunRewardCalculator(0, 0, 0, -1)));
    }

    private void TestRecaps()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");

        RunRecapBuilder builder = new RunRecapBuilder(_calculator);

        RunRecap vault = builder.Build(_vault);
        RunRecap mixed = builder.Build(_mixed);
        RunRecap busted = builder.Build(_busted);
        RunRecap timeUp = builder.Build(_timeUp);

        Check("A vault run is titled VAULT CRACKED with the loot line",
            vault.Title == "VAULT CRACKED"
            && vault.Subtitle == "Every guard fooled. You take the loot."
            && vault.VaultCracked && vault.EndReason == RunEndReason.AllGatesPlayed);

        Check("A vault run lists every guard as passed, with names, colors and reasons",
            vault.Gates.Count == 2
            && vault.Gates[0].Status == GateRecapStatus.Passed && vault.Gates[1].Status == GateRecapStatus.Passed
            && vault.Gates[0].GuardName == "Gus" && vault.Gates[1].GuardName == "Vince"
            && vault.Gates[0].GuardColor == gus.Color
            && vault.Gates[0].Reason == "found their weak spot" && vault.Gates[1].Reason == "story held up");

        Check("A vault run remembers what was said at each gate",
            vault.MemoryLines.Count == 2
            && vault.MemoryLines[0] == "Gus: you said plumber twice."
            && vault.MemoryLines[1] == "Vince: you said plumber twice.");

        Check("The recap carries the reward numbers",
            vault.Reward.Rep == 35 && vault.Reward.Favors == 40 && vault.Reward.VaultBonus);

        Check("A run that played every gate without a full clear is titled RUN COMPLETE",
            mixed.Title == "RUN COMPLETE" && mixed.Subtitle == "1/2 guards fooled" && !mixed.VaultCracked
            && mixed.Gates[0].Status == GateRecapStatus.Passed && mixed.Gates[1].Status == GateRecapStatus.Caught
            && mixed.Gates[1].Reason == "hit a nerve");

        bool firstThreeCaught = true;

        for (int i = 0; i < 3; i++)
        {
            if (busted.Gates[i].Status != GateRecapStatus.Caught)
            {
                firstThreeCaught = false;
            }
        }

        Check("A run that ran out of strikes is BUSTED and shows the unplayed guard as not reached",
            busted.Title == "BUSTED" && busted.Subtitle == "0/4 guards fooled"
            && busted.EndReason == RunEndReason.OutOfStrikes && !busted.VaultCracked
            && busted.Gates.Count == 4 && firstThreeCaught
            && busted.Gates[3].Status == GateRecapStatus.NotReached
            && busted.Gates[3].GuardName == "Gus" && busted.Gates[3].Reason == "not reached"
            && busted.MemoryLines.Count == 3 && busted.Reward.Rep == 0 && busted.Reward.Favors == 0);

        Check("A run that timed out is titled TIME'S UP and the last gate says why",
            timeUp.Title == "TIME'S UP" && timeUp.Subtitle == "1/2 guards fooled"
            && timeUp.Gates[1].Status == GateRecapStatus.Caught && timeUp.Gates[1].Reason == "ran out of time"
            && timeUp.MemoryLines[1] == "Vince: you never said a word.");

        RunSession unfinished = new RunSession(new List<GuardArchetypeSO> { gus }, 3);
        unfinished.BeginNextGate();

        Check("An unfinished run cannot be recapped",
            Throws<InvalidOperationException>(() => builder.Build(unfinished)));

        Check("A null run is rejected for a recap",
            Throws<ArgumentNullException>(() => builder.Build(null)));

        Check("A recap builder needs a reward calculator",
            Throws<ArgumentNullException>(() => new RunRecapBuilder(null)));
    }

    private EncounterService CreateService(ILieLedgerReader ledger)
    {
        GateRules rules = GateRules.FromBalance(balance);

        return new EncounterService(
            new RuleJudge(new CannedReplyProvider()),
            new SuspicionCalculator(SuspicionRuleSet.CreateDefault(balance)),
            rules,
            new GateOutcomeEvaluator(rules),
            library.Claims,
            library.Tactics,
            ledger);
    }

    private RunSession PlayRun(int maxStrikes, params (GuardArchetypeSO guard, string claim, string tactic)[] steps)
    {
        List<GuardArchetypeSO> guards = new List<GuardArchetypeSO>();

        foreach (var step in steps)
        {
            guards.Add(step.guard);
        }

        RunSession run = new RunSession(guards, maxStrikes);

        foreach (var step in steps)
        {
            if (run.Status == RunStatus.Completed)
            {
                break;
            }

            run.BeginNextGate();
            run.CompleteGate(PlayToEnd(_plain, step.guard, step.claim, step.tactic));
        }

        return run;
    }

    private static GateSession PlayToEnd(EncounterService service, GuardArchetypeSO guard, string claimId, string tacticId)
    {
        GateSession session = service.StartGate(guard);

        while (!session.IsFinished)
        {
            service.SubmitAsync(session, new PlayerChoice(claimId, tacticId), string.Empty).Wait();
        }

        return session;
    }

    private static GateSession PlayChoices(EncounterService service, GuardArchetypeSO guard, params (string claim, string tactic)[] choices)
    {
        GateSession session = service.StartGate(guard);

        foreach (var choice in choices)
        {
            if (session.IsFinished)
            {
                break;
            }

            service.SubmitAsync(session, new PlayerChoice(choice.claim, choice.tactic), string.Empty).Wait();
        }

        return session;
    }

    private static string Reason(GateSession gate)
    {
        return GateReasonDescriber.Describe(gate);
    }

    private static string Memory(GateSession gate)
    {
        return GateMemoryDescriber.Describe(gate);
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