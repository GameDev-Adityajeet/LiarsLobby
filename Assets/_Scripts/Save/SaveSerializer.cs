using System;
using UnityEngine;

public interface ISaveSerializer
{
    string Serialize(SaveData data);
    bool TryDeserialize(string json, out SaveData data);
}

public sealed class JsonSaveSerializer : ISaveSerializer
{
    public string Serialize(SaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        return JsonUtility.ToJson(data);
    }

    public bool TryDeserialize(string json, out SaveData data)
    {
        data = null;

        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception)
        {
            data = null;
            return false;
        }

        return data != null;
    }
}