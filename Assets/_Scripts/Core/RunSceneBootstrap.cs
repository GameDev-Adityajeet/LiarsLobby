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
    [SerializeField] private IdleBarkDriver idleBarkDriver;
    [SerializeField] private GuardView guardView;
    [SerializeField] private JuiceExecutor juice;

    [Header("Playtest settings")]
    [SerializeField, Min(0)] private int playerRep = 0;
    [SerializeField, Min(1)] private int gatesPerRun = 4;
    [SerializeField, Min(0f)] private float thinkTimeOverride = 0f;
    [SerializeField] private bool logAttempts = true;

    private LieLedger _ledger;
    private EncounterService _service;
    private RunFlow _flow;
    private RunRewardGranter _granter;
    private GuardMemoryRecorder _recorder;
    private GreetingPresenter _greetings;
    private DailyRunTracker _daily;
    private CaseFileRecorder _caseFiles;
    private GameAudioDirector _audioDirector;
    private GameJuiceDirector _juiceDirector;

    private void Start()
    {
        if (library == null || balance == null || encounter == null || run == null
            || timerDriver == null || resultsView == null || idleBarkDriver == null || guardView == null)
        {
            Debug.LogError("RunSceneBootstrap is missing a reference.", this);
            return;
        }

        if (library.Guards.All.Count == 0)
        {
            Debug.LogError("The Content Library has no guards.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        SaveLoadResult loadResult = save.Load();

        ISystemClock clock = new SystemClock();
        PlayerProgressService progress = new PlayerProgressService(save);
        MemoryService memory = new MemoryService(save, clock, MemoryService.DefaultDecayDays);
        DailyService dailyService = new DailyService(save, clock);

        Debug.Log("SAVE | " + loadResult + " | Rep " + progress.Rep + " | Favors " + progress.Favors
            + " | runs played " + progress.RunsPlayed + " | guards who remember you " + save.Data.guardMemories.Count);

        IJudge judge = new RuleJudge(new PersonalityReplyProvider(GuardDialogueCatalog.CreateDefault(), new CannedReplyProvider()));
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
            _ledger,
            memory);

        IGuardSelector selector = new MemoryGuardSelector(new ShuffleGuardSelector(new System.Random()), memory);

        bool dailyRequested = new SceneRunRequest().TakeDaily();
        bool dailyAvailable = dailyRequested && dailyService.IsAvailable;

        if (dailyAvailable)
        {
            selector = new OneShotGuardSelector(new DailyGuardSelector(dailyService.TodaySeed), selector);
        }
        else if (dailyRequested)
        {
            Debug.Log("DAILY | today's daily was already played, starting a normal run.");
        }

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

        _granter = new RunRewardGranter(_flow, rewards, progress);
        _recorder = new GuardMemoryRecorder(_flow, memory);
        _caseFiles = new CaseFileRecorder(_flow, new CaseFileService(save));

        if (dailyAvailable)
        {
            _daily = new DailyRunTracker(_flow, dailyService);
            _daily.Completed += OnDailyCompleted;
            Debug.Log("DAILY | today's seeded run started (seed " + dailyService.TodaySeed + ")");
        }

        IPlayerProgress chipProgress = progress;

        if (playerRep > 0)
        {
            chipProgress = new BonusRepProgress(progress, playerRep);
        }

        timerDriver.Initialize(timer);
        idleBarkDriver.Initialize(new TraitBarkSource());
        encounter.Initialize(_service);

        run.Initialize(
            _flow,
            library.Claims,
            library.Tactics,
            chipProgress,
            timer,
            recapBuilder,
            resultsView);

        IGreetingProvider greetingProvider = new MemoryGreetingProvider(memory, CallbackCatalog.CreateDefault(), library.Claims);
        _greetings = new GreetingPresenter(_flow, greetingProvider, SayGreeting);

        IAudioPlayer audio = AudioManager.GetOrCreate();
        _audioDirector = new GameAudioDirector(_flow, _service, timer, audio);

        TimerTickDriver tickDriver = new GameObject("TimerTicks").AddComponent<TimerTickDriver>();
        tickDriver.Initialize(timer, audio);
        
        if (juice != null)
        {
            _juiceDirector = new GameJuiceDirector(_flow, _service, timer, juice);
        }
        
        run.StartRun();
    }

    private void OnDestroy()
    {
        if (_service != null && _flow != null)
        {
            _service.AttemptCompleted -= _flow.RecordAttempt;
            _service.AttemptCompleted -= LogAttempt;
        }

        if (_granter != null)
        {
            _granter.Dispose();
            _granter = null;
        }

        if (_recorder != null)
        {
            _recorder.Dispose();
            _recorder = null;
        }

        if (_greetings != null)
        {
            _greetings.Dispose();
            _greetings = null;
        }
        
        if (_caseFiles != null)
        {
            _caseFiles.Dispose();
            _caseFiles = null;
        }
        
        if (_audioDirector != null)
        {
            _audioDirector.Dispose();
            _audioDirector = null;
        }
        
        if (_juiceDirector != null)
        {
            _juiceDirector.Dispose();
            _juiceDirector = null;
        }
        
        if (_daily != null)
        {
            _daily.Completed -= OnDailyCompleted;
            _daily.Dispose();
            _daily = null;
        }
    }

    private void OnDailyCompleted(DailyCompletion completion)
    {
        Debug.Log("DAILY | complete | streak " + completion.Streak + " | +" + completion.FavorsAwarded + " Favors");
    }

    private void SayGreeting(string line)
    {
        Debug.Log("MEMORY | greeting shown: " + line);
        guardView.Say(line);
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