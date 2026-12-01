using System;

public static class Easing
{
    public static float Clamp01(float t)
    {
        if (float.IsNaN(t) || t < 0f)
        {
            return 0f;
        }

        return t > 1f ? 1f : t;
    }

    public static float EaseOutQuad(float t)
    {
        t = Clamp01(t);
        return 1f - (1f - t) * (1f - t);
    }

    public static float EaseOutBack(float t)
    {
        t = Clamp01(t);

        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = t - 1f;

        return 1f + c3 * u * u * u + c1 * u * u;
    }
}

public static class PunchCurve
{
    public static float Value(float t)
    {
        t = Easing.Clamp01(t);
        return (float)Math.Sin(t * Math.PI * 3.0) * (1f - t);
    }
}

public static class ShakeCurve
{
    public static float OffsetX(float t, float intensity, int seed)
    {
        return Offset(t, intensity, seed * 12.9898f, 47f);
    }

    public static float OffsetY(float t, float intensity, int seed)
    {
        return Offset(t, intensity, seed * 78.233f + 1.7f, 53f);
    }

    private static float Offset(float t, float intensity, float phase, float frequency)
    {
        if (float.IsNaN(intensity) || intensity <= 0f || float.IsNaN(t) || t >= 1f)
        {
            return 0f;
        }

        t = Easing.Clamp01(t);
        float decay = (1f - t) * (1f - t);

        return (float)Math.Sin(t * frequency + phase) * intensity * decay;
    }
}