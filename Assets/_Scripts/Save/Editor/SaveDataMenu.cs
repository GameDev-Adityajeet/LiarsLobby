using UnityEditor;
using UnityEngine;

public static class SaveDataMenu
{
    [MenuItem("Liars Lobby/Show Save Data")]
    public static void Show()
    {
        PlayerPrefsSaveStorage storage = new PlayerPrefsSaveStorage();

        if (storage.TryRead(SaveKeys.PlayerSave, out string json))
        {
            Debug.Log("SAVE DATA: " + json);
        }
        else
        {
            Debug.Log("SAVE DATA: nothing saved yet.");
        }
    }

    [MenuItem("Liars Lobby/Reset Save Data")]
    public static void Reset()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop Play mode before resetting the save data.");
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Reset save data",
            "This deletes your saved Rep, Favors and stats. Continue?",
            "Delete it",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        PlayerPrefsSaveStorage storage = new PlayerPrefsSaveStorage();
        storage.Delete(SaveKeys.PlayerSave);
        storage.Delete(SaveKeys.PlayerSave + SaveKeys.CorruptSuffix);

        Debug.Log("Save data reset.");
    }
}