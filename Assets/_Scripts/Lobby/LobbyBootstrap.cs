using UnityEngine;

public class LobbyBootstrap : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private LobbyView lobbyView;

    private void Start()
    {
        if (library == null || lobbyView == null)
        {
            Debug.LogError("LobbyBootstrap is missing a reference. Check Library and Lobby View.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        SaveLoadResult result = save.Load();

        MemoryService memory = new MemoryService(save, new SystemClock(), MemoryService.DefaultDecayDays);
        IGreetingProvider greetings = new MemoryGreetingProvider(memory, CallbackCatalog.CreateDefault(), library.Claims);

        LobbyModelBuilder builder = new LobbyModelBuilder(
            library.Guards, library.Claims, library.Tactics, memory, greetings);

        LobbyModel model = builder.Build(save.Data);
        lobbyView.Show(model);

        Debug.Log("LOBBY | " + result + " | Rep " + model.Rep + " | Favors " + model.Favors
                  + " | guards who remember you " + model.RememberingGuards);
    }
}