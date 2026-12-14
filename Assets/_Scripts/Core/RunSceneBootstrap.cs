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
    [SerializeField] private ResultsRevealer resultsRevealer;
    [SerializeField] private IdleBarkDriver idleBarkDriver;
    [SerializeField] private GuardView guardView;
    [SerializeField] private JuiceExecutor juice;
    [SerializeField] private TutorialHintView tutorialHints;
    [SerializeField] private LlmJudgeRunner llmRunner;
    [SerializeField] private IntroCardView introCard;
    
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
    private TutorialDirector _tutorial;
    private EventLogger _logger;
    private AnalyticsDirector _analytics;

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

        RuleJudge ruleJudge = new RuleJudge(new PersonalityReplyProvider(GuardDialogueCatalog.CreateDefault(), new CannedReplyProvider()));
        IJudge judge = ruleJudge;

        if (llmRunner != null && llmRunner.IsConfigured)
        {
            judge = new CompositeJudge(
                ruleJudge,
                llmRunner.Judge,
                DeviceIdProvider.Get(),
                guard => MemorySummaryFor(memory, guard),
                () => _ledger == null || _ledger.UsedTags.Count == 0 ? "none" : string.Join(", ", _ledger.UsedTags));
        }
        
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
        bool tutorialPending = !save.Data.tutorialDone && tutorialHints != null;
        bool dailyAvailable = dailyRequested && dailyService.IsAvailable && !tutorialPending;

        if (dailyAvailable)
        {
            selector = new OneShotGuardSelector(new DailyGuardSelector(dailyService.TodaySeed), selector);
        }
        else if (dailyRequested)
        {
            Debug.Log("DAILY | daily skipped (tutorial first, or already played). Starting a normal run.");
        }

        if (tutorialPending)
        {
            selector = new OneShotGuardSelector(
                new FixedGuardSelector(new[] { "g_gus", "g_marcus" }, selector), selector);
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
        encounter.SetFreeTextBudget(new FreeTextBudget(save, clock));

        run.Initialize(
            _flow,
            library.Claims,
            library.Tactics,
            chipProgress,
            timer,
            recapBuilder,
            resultsRevealer != null ? (IRunResultsPresenter)resultsRevealer : resultsView);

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
        
        if (tutorialPending)
        {
            _tutorial = new TutorialDirector(_flow, _service, save, tutorialHints);
            tutorialHints.SkipRequested += _tutorial.Skip;
            Debug.Log("TUTORIAL | first run: Gus and Marcus, with hints.");
            if (introCard != null)
            {
                encounter.IsPaused = true;
                tutorialHints.gameObject.SetActive(false);

                introCard.Show(() =>
                {
                    encounter.IsPaused = false;
                    tutorialHints.gameObject.SetActive(true);
                });
            }
        }
        
        _logger = new EventLogger(new IEventSink[]
        {
            new LocalEventStore(new PlayerPrefsEventStorage(), LocalEventStore.DefaultCapacity),
            new ConsoleEventSink()
        });

        string runMode = tutorialPending ? "tutorial" : (dailyAvailable ? "daily" : "normal");
        _analytics = new AnalyticsDirector(_flow, _service, _logger, judge as ILlmObserver, runMode, progress);
        encounter.FreeTextCapHit += OnFreeTextCapHit;
        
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
        
        if (_tutorial != null)
        {
            if (tutorialHints != null)
            {
                tutorialHints.SkipRequested -= _tutorial.Skip;
            }

            _tutorial.Dispose();
            _tutorial = null;
        }
        
        
        if (_analytics != null)
        {
            if (encounter != null)
            {
                encounter.FreeTextCapHit -= OnFreeTextCapHit;
            }

            _analytics.Dispose();
            _analytics = null;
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

    private static string MemorySummaryFor(IGuardMemoryReader memory, GuardArchetypeSO guard)
    {
        if (memory == null || guard == null || !memory.TryGet(guard.Id, out GuardMemory entry))
        {
            return "none";
        }

        string outcome = entry.lastGatePassed ? "the player fooled you" : "you caught the player";
        return "Last visit the player claimed " + entry.lastClaimId + " and " + outcome + ".";
    }
    
    private void OnFreeTextCapHit()
    {
        if (_logger != null)
        {
            _logger.Log(AnalyticsEvents.FreeTextCapHit());
        }
    }
    
    private void SayGreeting(string line)
    {
        Debug.Log("MEMORY | greeting shown: " + line);
        
        if (_logger != null)
        {
            string guardId = encounter.Session != null ? encounter.Session.Guard.Id : "unknown";
            _logger.Log(AnalyticsEvents.MemoryCallbackShown(guardId));
        }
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
            + " | tags used: " + string.Join(", ", _ledger.UsedTags)
            + " | judge " + outcome.JudgeResult.Source);
    }
}