using UnityEngine;

public class CaseFilesBootstrap : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private CaseFilesView view;

    private void Start()
    {
        if (library == null || view == null)
        {
            Debug.LogError("CaseFilesBootstrap is missing a reference. Check Library and View.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        CaseFileModelBuilder builder = new CaseFileModelBuilder(
            library.Guards, library.Claims, library.Tactics, new CaseFileService(save));

        CaseFileModel model = builder.Build();
        view.Show(model);

        Debug.Log("CASE FILES | clues found " + model.CluesFound + " / " + model.CluesTotal);
    }
}