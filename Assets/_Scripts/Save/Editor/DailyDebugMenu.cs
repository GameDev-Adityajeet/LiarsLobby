using System;
using UnityEditor;
using UnityEngine;

public static class DailyDebugMenu
{
    [MenuItem("Liars Lobby/Reset Daily Progress")]
    public static void ResetDaily()
    {
        Edit(data =>
        {
            data.lastDailyDay = 0;
            data.dailyStreak = 0;
            data.bestDailyStreak = 0;
        }, "Daily progress reset.");
    }

    [MenuItem("Liars Lobby/Pretend Daily Was Yesterday (streak 3)")]
    public static void PretendYesterday()
    {
        int yesterday = new SystemClock().Today - 1;

        Edit(data =>
        {
            data.lastDailyDay = yesterday;
            data.dailyStreak = 3;
            data.bestDailyStreak = Mathf.Max(data.bestDailyStreak, 3);
        }, "The daily now counts as played yesterday with a streak of 3.");
    }

    private static void Edit(Action<SaveData> change, string message)
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Stop Play mode first.");
            return;
        }

        PlayerPrefsSaveStorage storage = new PlayerPrefsSaveStorage();
        JsonSaveSerializer serializer = new JsonSaveSerializer();
        SaveData data = new SaveData();

        if (storage.TryRead(SaveKeys.PlayerSave, out string json))
        {
            if (!serializer.TryDeserialize(json, out SaveData loaded))
            {
                Debug.LogWarning("The save data could not be read.");
                return;
            }

            data = loaded;
        }

        data.Sanitize();
        change(data);
        storage.Write(SaveKeys.PlayerSave, serializer.Serialize(data));

        Debug.Log(message);
    }
}