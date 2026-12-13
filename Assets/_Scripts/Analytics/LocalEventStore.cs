using System;
using System.Collections.Generic;
using UnityEngine;

public interface IEventStorage
{
    string Read();
    void Write(string text);
    void Clear();
}

public sealed class MemoryEventStorage : IEventStorage
{
    public string Text { get; private set; } = string.Empty;
    public int Writes { get; private set; }

    public string Read()
    {
        return Text;
    }

    public void Write(string text)
    {
        Text = text ?? string.Empty;
        Writes++;
    }

    public void Clear()
    {
        Text = string.Empty;
    }
}

public sealed class PlayerPrefsEventStorage : IEventStorage
{
    public const string Key = "liars_lobby.events";

    public string Read()
    {
        return PlayerPrefs.GetString(Key, string.Empty);
    }

    public void Write(string text)
    {
        PlayerPrefs.SetString(Key, text ?? string.Empty);
        PlayerPrefs.Save();
    }

    public void Clear()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}

public sealed class LocalEventStore : IEventSink
{
    public const int DefaultCapacity = 200;

    private readonly IEventStorage _storage;
    private readonly int _capacity;
    private readonly List<string> _lines = new List<string>();

    public int Count => _lines.Count;
    public IReadOnlyList<string> Lines => _lines;

    public LocalEventStore(IEventStorage storage, int capacity)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));

        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "The capacity must be at least one event.");
        }

        _capacity = capacity;

        foreach (string line in (_storage.Read() ?? string.Empty).Split('\n'))
        {
            string trimmed = line.Trim();

            if (trimmed.Length > 0)
            {
                _lines.Add(trimmed);
            }
        }

        Trim();
    }

    public void Write(AnalyticsEvent analyticsEvent)
    {
        if (analyticsEvent == null)
        {
            throw new ArgumentNullException(nameof(analyticsEvent));
        }

        _lines.Add(analyticsEvent.ToJsonLine());
        Trim();
        _storage.Write(string.Join("\n", _lines));
    }

    public void Clear()
    {
        _lines.Clear();
        _storage.Clear();
    }

    private void Trim()
    {
        while (_lines.Count > _capacity)
        {
            _lines.RemoveAt(0);
        }
    }
}

public sealed class ConsoleEventSink : IEventSink
{
    public void Write(AnalyticsEvent analyticsEvent)
    {
        Debug.Log("EVENT | " + analyticsEvent.ToJsonLine());
    }
}