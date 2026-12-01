using UnityEngine;
using UnityEngine.UI;

public class SceneAudio : MonoBehaviour
{
    [SerializeField] private MusicId music = MusicId.Lobby;
    [SerializeField] private bool addButtonSounds = true;

    private void Start()
    {
        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        AudioManager manager = AudioManager.GetOrCreate();
        new AudioSettingsService(save, manager).Apply();
        manager.PlayMusic(music);

        if (!addButtonSounds)
        {
            return;
        }

        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if (button.GetComponent<ButtonSound>() == null)
            {
                button.gameObject.AddComponent<ButtonSound>();
            }
        }
    }
}