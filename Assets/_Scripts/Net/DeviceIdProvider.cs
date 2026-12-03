using System;
using UnityEngine;

public static class DeviceIdProvider
{
    private const string Key = "ll_device_id";

    public static string Get()
    {
        string id = PlayerPrefs.GetString(Key, "");
        if (string.IsNullOrEmpty(id))
        {
            id = Guid.NewGuid().ToString("N");
            PlayerPrefs.SetString(Key, id);
            PlayerPrefs.Save();
        }
        return id;
    }
}