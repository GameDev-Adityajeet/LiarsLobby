using System;
using UnityEngine;

public enum JuiceEvent
{
    Hooked,
    Annoyed,
    Passed,
    Caught,
    VaultCracked,
    TimeUp
}

public sealed class JuiceRecipe
{
    public float ShakePixels { get; }
    public float ShakeSeconds { get; }
    public Color FlashColor { get; }
    public float FlashAlpha { get; }
    public float FlashSeconds { get; }
    public float GuardPunch { get; }

    public JuiceRecipe(
        float shakePixels,
        float shakeSeconds,
        Color flashColor,
        float flashAlpha,
        float flashSeconds,
        float guardPunch)
    {
        ShakePixels = shakePixels;
        ShakeSeconds = shakeSeconds;
        FlashColor = flashColor;
        FlashAlpha = flashAlpha;
        FlashSeconds = flashSeconds;
        GuardPunch = guardPunch;
    }
}

public static class JuiceRecipes
{
    private static readonly Color Green = Rgb(0x4C, 0xC3, 0x8A);
    private static readonly Color Red = Rgb(0xE4, 0x57, 0x2E);
    private static readonly Color Gold = Rgb(0xF2, 0xA9, 0x3B);
    private static readonly Color None = new Color(1f, 1f, 1f, 1f);

    public static JuiceRecipe For(JuiceEvent juiceEvent)
    {
        switch (juiceEvent)
        {
            case JuiceEvent.Hooked:
                return new JuiceRecipe(0f, 0.2f, None, 0f, 0.2f, 0.08f);

            case JuiceEvent.Annoyed:
                return new JuiceRecipe(6f, 0.25f, None, 0f, 0.2f, 0f);

            case JuiceEvent.Passed:
                return new JuiceRecipe(0f, 0.2f, Green, 0.25f, 0.35f, 0.05f);

            case JuiceEvent.Caught:
                return new JuiceRecipe(18f, 0.4f, Red, 0.35f, 0.4f, 0f);

            case JuiceEvent.VaultCracked:
                return new JuiceRecipe(0f, 0.2f, Gold, 0.45f, 0.7f, 0.12f);

            case JuiceEvent.TimeUp:
                return new JuiceRecipe(22f, 0.5f, Red, 0.4f, 0.5f, 0f);

            default:
                throw new ArgumentOutOfRangeException(nameof(juiceEvent), "No recipe for " + juiceEvent + ".");
        }
    }

    private static Color Rgb(int r, int g, int b)
    {
        return new Color(r / 255f, g / 255f, b / 255f, 1f);
    }
}