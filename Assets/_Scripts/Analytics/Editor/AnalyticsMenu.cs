using UnityEditor;
using UnityEngine;

public static class AnalyticsMenu
{
    [MenuItem("Liars Lobby/Show Analytics Log")]
    public static void Show()
    {
        LocalEventStore store = new LocalEventStore(new PlayerPrefsEventStorage(), LocalEventStore.DefaultCapacity);

        Debug.Log("ANALYTICS | " + store.Count + " stored events (newest last).");

        foreach (string line in store.Lines)
        {
            Debug.Log(line);
        }
    }

    [MenuItem("Liars Lobby/Clear Analytics Log")]
    public static void Clear()
    {
        new LocalEventStore(new PlayerPrefsEventStorage(), LocalEventStore.DefaultCapacity).Clear();
        Debug.Log("ANALYTICS | stored events cleared.");
    }
}