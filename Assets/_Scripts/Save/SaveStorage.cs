using System;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveStorage
{
    bool TryRead(string key, out string value);
    void Write(string key, string value);
    void Delete(string key);
}

public sealed class PlayerPrefsSaveStorage : ISaveStorage
{
    public bool TryRead(string key, out string value)
    {
        if (string.IsNullOrEmpty(key) || !PlayerPrefs.HasKey(key))
        {
            value = null;
            return false;
        }

        value = PlayerPrefs.GetString(key, string.Empty);
        return true;
    }

    public void Write(string key, string value)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("A storage key is required.", nameof(key));
        }

        PlayerPrefs.SetString(key, value ?? string.Empty);
        PlayerPrefs.Save();
    }

    public void Delete(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return;
        }

        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }
}

public sealed class MemorySaveStorage : ISaveStorage
{
    private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

    public bool TryRead(string key, out string value)
    {
        if (string.IsNullOrEmpty(key))
        {
            value = null;
            return false;
        }

        return _values.TryGetValue(key, out value);
    }

    public void Write(string key, string value)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("A storage key is required.", nameof(key));
        }

        _values[key] = value ?? string.Empty;
    }

    public void Delete(string key)
    {
        if (!string.IsNullOrEmpty(key))
        {
            _values.Remove(key);
        }
    }
}