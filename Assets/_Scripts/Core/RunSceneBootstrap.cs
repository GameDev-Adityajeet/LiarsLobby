using System.Collections.Generic;
using UnityEngine;

public class RunSceneBootstrap : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private GameBalanceSO balance;

    [Header("Scene")]
    [SerializeField] private EncounterController encounter;
    [SerializeField] private RunController run;
    [SerializeField] private ThinkTimerDriver timerDriver;
    [SerializeField] private RunResultsView resultsView;

    [Header("Playtest settings")]
    [SerializeField, Min(0)] private int playerRep = 0;
    [SerializeField, Min(1)] private int gatesPerRun = 4;
    [SerializeField, Min(0f)] private float thinkTimeOverride = 0f;
    [SerializeField] private bool logAttempts = true;

    private LieLedger _ledger;
    private EncounterService _service;
    private RunFlow _flow;

    private void Start()
    {
        if (library == null || balance == null || encounter == null || run == null
            || timerDriver == null || resultsView == null)
        {
            Debug.LogError("RunSceneBootstrap is missing a reference.", this);
            return;
        }

        if (library.Guards.All.Count == 0)
        {
            Debug.LogError("The Content Library has no guards.", this);
            return;
        }

        IJudge judge = new RuleJudge(new CannedReplyProvider());
        SuspicionCalculator calculator = new SuspicionCalculator(SuspicionRuleSet.CreateDefault(balance));
        GateRules rules = GateRules.FromBalance(balance);
        IGateOutcomeEvaluator evaluator = new GateOutcomeEvaluator(rules);

        _ledger = new LieLedger();

        _service = new EncounterService(
            judge,
            calculator,
            rules,
            evaluator,
            library.Claims,
            library.Tactics,
            _ledger);

        IGuardSelector selector = new ShuffleGuardSelector(new System.Random());
        _flow = new RunFlow(library.Guards, selector, _ledger, gatesPerRun, balance.MaxStrikes);

        _service.AttemptCompleted += _flow.RecordAttempt;

        if (logAttempts)
        {
            _service.AttemptCompleted += LogAttempt;
        }

        float thinkTime = thinkTimeOverride > 0f ? thinkTimeOverride : balance.ThinkTimeSeconds;
        ThinkTimer timer = new ThinkTimer(thinkTime, balance.LowTimeSeconds);

        IRunRewardCalculator rewards = new RunRewardCalculator(
            balance.RepPerPass,
            balance.FavorsPerPass,
            balance.VaultBonusRep,
            balance.VaultBonusFavors);

        IRunRecapBuilder recapBuilder = new RunRecapBuilder(rewards);

        timerDriver.Initialize(timer);
        encounter.Initialize(_service);

        run.Initialize(
            _flow,
            library.Claims,
            library.Tactics,
            new FixedPlayerProgress(playerRep),
            timer,
            recapBuilder,
            resultsView);

        run.StartRun();
    }

    private void OnDestroy()
    {
        if (_service != null && _flow != null)
        {
            _service.AttemptCompleted -= _flow.RecordAttempt;
            _service.AttemptCompleted -= LogAttempt;
        }
    }

    private void LogAttempt(GateAttemptOutcome outcome)
    {
        List<string> factors = new List<string>();

        foreach (SuspicionFactor factor in outcome.Change.Factors)
        {
            factors.Add(factor.Type + " " + factor.Value);
        }

        string guardName = encounter.Session != null ? encounter.Session.Guard.DisplayName : "?";

        Debug.Log(
            "ATTEMPT | " + guardName + " | "
            + outcome.Record.Claim.DisplayName + " + " + outcome.Record.Tactic.DisplayName
            + " | delta " + outcome.Change.Delta
            + " (" + string.Join(", ", factors) + ")"
            + " | tags used: " + string.Join(", ", _ledger.UsedTags));
    }
}