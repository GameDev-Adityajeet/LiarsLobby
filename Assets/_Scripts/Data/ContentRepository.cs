using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ContentRepository<T> : IContentRepository<T> where T : ContentDefinitionSO
{
    [SerializeField] private List<T> items = new List<T>();

    [NonSerialized] private Dictionary<string, T> _lookup;

    public IReadOnlyList<T> All => items;

    public bool TryGet(string id, out T item)
    {
        EnsureLookup();

        if (string.IsNullOrEmpty(id))
        {
            item = null;
            return false;
        }

        return _lookup.TryGetValue(id, out item);
    }

    public T Get(string id)
    {
        if (TryGet(id, out T item))
        {
            return item;
        }

        Debug.LogError($"No {typeof(T).Name} with id '{id}' was found in the Content Library.");
        return null;
    }

    public void ResetCache()
    {
        _lookup = null;
    }

    public int Validate(string label)
    {
        int problems = 0;
        HashSet<string> seenIds = new HashSet<string>();

        for (int i = 0; i < items.Count; i++)
        {
            T item = items[i];

            if (item == null)
            {
                Debug.LogWarning($"{label}: slot {i} is empty.");
                problems++;
                continue;
            }

            if (string.IsNullOrWhiteSpace(item.Id))
            {
                Debug.LogWarning($"{label}: '{item.name}' has no Id.", item);
                problems++;
                continue;
            }

            if (!seenIds.Add(item.Id))
            {
                Debug.LogWarning($"{label}: duplicate Id '{item.Id}' on '{item.name}'.", item);
                problems++;
            }
        }

        return problems;
    }

    private void EnsureLookup()
    {
        if (_lookup != null)
        {
            return;
        }

        _lookup = new Dictionary<string, T>();

        foreach (T item in items)
        {
            if (item == null || string.IsNullOrEmpty(item.Id))
            {
                continue;
            }

            if (!_lookup.TryAdd(item.Id, item))
            {
                Debug.LogError($"Duplicate id '{item.Id}' in {typeof(T).Name} library.");
            }
        }
    }
}