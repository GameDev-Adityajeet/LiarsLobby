using System;
using System.Collections.Generic;

public sealed class BalanceSimulator
{
    private readonly IContentRepository<GuardArchetypeSO> _guards;
    private readonly IContentRepository<ClaimSO> _claims;
    private readonly IContentRepository<TacticSO> _tactics;
    private readonly IJudge _judge;
    private readonly SuspicionCalculator _calculator;
    private readonly GateRules _rules;
    private readonly IGateOutcomeEvaluator _evaluator;
    private readonly int _gatesPerRun;
    private readonly int _maxStrikes;

    public BalanceSimulator(
        IContentRepository<GuardArchetypeSO> guards,
        IContentRepository<ClaimSO> claims,
        IContentRepository<TacticSO> tactics,
        IJudge judge,
        SuspicionCalculator calculator,
        GateRules rules,
        IGateOutcomeEvaluator evaluator,
        int gatesPerRun,
        int maxStrikes)
    {
        _guards = guards ?? throw new ArgumentNullException(nameof(guards));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        _judge = judge ?? throw new ArgumentNullException(nameof(judge));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));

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

    public SimulationResult Simulate(PlayerProfile profile, int rep, int runCount, int seed, bool withMemory = false)
    {
        if (profile == null)
        {
            throw new ArgumentNullException(nameof(profile));
        }

        if (rep < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rep), "Rep cannot be negative.");
        }

        if (runCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(runCount), "Simulate at least one run.");
        }

        List<ClaimSO> claims = UnlockedClaims(rep);
        List<TacticSO> tactics = UnlockedTactics(rep);

        if (claims.Count == 0 || tactics.Count == 0)
        {
            throw new InvalidOperationException("Nothing is unlocked at Rep " + rep + ".");
        }

        System.Random random = new System.Random(seed);
        IPlayerStrategy strategy = profile.CreateStrategy(random);

        LieLedger ledger = new LieLedger();
        MemoryService memory = null;
        IGuardSelector selector = new ShuffleGuardSelector(random);

        if (withMemory)
        {
            memory = new MemoryService(new InMemorySaveService(), new FixedSystemClock(20000), MemoryService.DefaultDecayDays);
            selector = new MemoryGuardSelector(selector, memory);
        }

        EncounterService service = new EncounterService(
            _judge, _calculator, _rules, _evaluator, _claims, _tactics, ledger, memory);

        service.AttemptCompleted += outcome => ledger.Record(outcome.Record.Claim);

        IMovePreviewer previewer = new SuspicionMovePreviewer(_judge, _calculator, ledger, memory, _claims);

        int gatesPlayed = 0;
        int gatesPassed = 0;
        int vaultRuns = 0;
        int bustedRuns = 0;

        for (int i = 0; i < runCount; i++)
        {
            ledger.Reset();

            RunSession run = new RunSession(selector.Select(_guards.All, _gatesPerRun), _maxStrikes);

            while (run.CanBeginNextGate)
            {
                GuardArchetypeSO guard = run.BeginNextGate();
                GateSession session = service.StartGate(guard);

                while (!session.IsFinished)
                {
                    StrategyContext context = new StrategyContext(
                        guard, session.NextAttemptNumber, claims, tactics, ledger, previewer);

                    PlayerChoice choice = strategy.Choose(context);
                    service.SubmitAsync(session, choice, string.Empty).Wait();
                }

                run.CompleteGate(session);

                if (memory != null)
                {
                    memory.RecordGate(session);
                }
            }

            gatesPlayed += run.FinishedGates.Count;
            gatesPassed += run.PassedCount;

            if (run.VaultCracked)
            {
                vaultRuns++;
            }

            if (run.EndReason == RunEndReason.OutOfStrikes)
            {
                bustedRuns++;
            }
        }

        return new SimulationResult(
            profile.Role, profile.Name, rep, runCount, gatesPlayed, gatesPassed, vaultRuns, bustedRuns, withMemory);
    }

    private List<ClaimSO> UnlockedClaims(int rep)
    {
        List<ClaimSO> list = new List<ClaimSO>();

        foreach (ClaimSO claim in _claims.All)
        {
            if (claim != null && claim.RequiredRep <= rep)
            {
                list.Add(claim);
            }
        }

        return list;
    }

    private List<TacticSO> UnlockedTactics(int rep)
    {
        List<TacticSO> list = new List<TacticSO>();

        foreach (TacticSO tactic in _tactics.All)
        {
            if (tactic != null && tactic.RequiredRep <= rep)
            {
                list.Add(tactic);
            }
        }

        return list;
    }
}