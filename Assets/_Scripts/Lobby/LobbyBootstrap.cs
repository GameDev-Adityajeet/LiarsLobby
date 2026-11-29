using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyBootstrap : MonoBehaviour
{
    private const string RunSceneName = "Run";

    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private LobbyView lobbyView;
    [SerializeField] private DailyPanelView dailyPanel;

    private void Start()
    {
        if (library == null || lobbyView == null || dailyPanel == null)
        {
            Debug.LogError("LobbyBootstrap is missing a reference. Check Library, Lobby View and Daily Panel.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        SaveLoadResult result = save.Load();

        ISystemClock clock = new SystemClock();
        MemoryService memory = new MemoryService(save, clock, MemoryService.DefaultDecayDays);
        IGreetingProvider greetings = new MemoryGreetingProvider(memory, CallbackCatalog.CreateDefault(), library.Claims);

        LobbyModelBuilder builder = new LobbyModelBuilder(
            library.Guards, library.Claims, library.Tactics, memory, greetings);

        LobbyModel model = builder.Build(save.Data);
        lobbyView.Show(model);

        DailyService daily = new DailyService(save, clock);
        dailyPanel.Show(daily.GetStatus());
        dailyPanel.PlayRequested += OnDailyRequested;

        Debug.Log("LOBBY | " + result + " | Rep " + model.Rep + " | Favors " + model.Favors
            + " | guards who remember you " + model.RememberingGuards);
    }

    private void OnDestroy()
    {
        if (dailyPanel != null)
        {
            dailyPanel.PlayRequested -= OnDailyRequested;
        }
    }

    private void OnDailyRequested()
    {
        if (!Application.CanStreamedLevelBeLoaded(RunSceneName))
        {
            Debug.LogError("Scene '" + RunSceneName + "' is not in the Build Profiles scene list.", this);
            return;
        }

        new SceneRunRequest().RequestDaily();
        SceneManager.LoadScene(RunSceneName);
    }
}