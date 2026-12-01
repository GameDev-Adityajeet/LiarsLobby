using System;
using UnityEngine;

public sealed class MotionProfile
{
    public static MotionProfile Full { get; } = new MotionProfile(1f, 1f, 1f);
    public static MotionProfile Reduced { get; } = new MotionProfile(0f, 0f, 0.4f);

    public float ShakeScale { get; }
    public float PunchScale { get; }
    public float FlashScale { get; }

    public MotionProfile(float shakeScale, float punchScale, float flashScale)
    {
        if (shakeScale < 0f || punchScale < 0f || flashScale < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(shakeScale), "Scales cannot be negative.");
        }

        ShakeScale = shakeScale;
        PunchScale = punchScale;
        FlashScale = flashScale;
    }

    public static MotionProfile For(bool reduceMotion)
    {
        return reduceMotion ? Reduced : Full;
    }
}

public interface IMotionStore
{
    bool ReduceMotion { get; set; }
}

public sealed class PlayerPrefsMotionStore : IMotionStore
{
    private const string Key = "liars_lobby.reduce_motion";

    public bool ReduceMotion
    {
        get { return PlayerPrefs.GetInt(Key, 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}