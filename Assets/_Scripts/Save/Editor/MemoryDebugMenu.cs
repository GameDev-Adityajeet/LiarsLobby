using UnityEditor;
using UnityEngine;

public static class MemoryDebugMenu
{
    private const int DaysToAge = 5;

    [MenuItem("Liars Lobby/Age Guard Memories By 5 Days")]
    public static void AgeMemories()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop Play mode before aging the memories.");
            return;
        }

        PlayerPrefsSaveStorage storage = new PlayerPrefsSaveStorage();
        JsonSaveSerializer serializer = new JsonSaveSerializer();

        if (!storage.TryRead(SaveKeys.PlayerSave, out string json))
        {
            Debug.Log("There is no save data to age.");
            return;
        }

        if (!serializer.TryDeserialize(json, out SaveData data))
        {
            Debug.LogWarning("The save data could not be read.");
            return;
        }

        data.Sanitize();

        foreach (GuardMemory memory in data.guardMemories)
        {
            memory.lastSeenDay -= DaysToAge;
        }

        storage.Write(SaveKeys.PlayerSave, serializer.Serialize(data));
        Debug.Log("Aged " + data.guardMemories.Count + " guard memories by " + DaysToAge + " days.");
    }
}