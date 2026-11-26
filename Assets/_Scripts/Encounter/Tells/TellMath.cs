using UnityEngine;

public static class TellMath
{
    public static float Arc(float t)
    {
        return Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
    }

    public static float Noise(float x, float seed)
    {
        return (Mathf.PerlinNoise(x, seed) - 0.5f) * 2f;
    }
}