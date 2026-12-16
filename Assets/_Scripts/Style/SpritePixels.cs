using System;

public static class SpritePixels
{
    // Alpha (0 to 1) of a rounded square that fills a texture of 'size' pixels, corner radius 'radius'.
    public static float RoundedRectAlpha(int x, int y, int size, int radius)
    {
        if (size < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "The size must be at least 2.");
        }

        if (radius < 0 || radius * 2 > size)
        {
            throw new ArgumentOutOfRangeException(nameof(radius), "The radius must fit inside the size.");
        }

        float half = size / 2f;
        float px = x + 0.5f;
        float py = y + 0.5f;

        float qx = Math.Abs(px - half) - (half - radius);
        float qy = Math.Abs(py - half) - (half - radius);

        float outsideX = Math.Max(qx, 0f);
        float outsideY = Math.Max(qy, 0f);
        float distance = (float)Math.Sqrt(outsideX * outsideX + outsideY * outsideY)
            + Math.Min(Math.Max(qx, qy), 0f) - radius;

        return Clamp01(0.5f - distance);
    }

    // A soft round glow: 1 in the middle, fading smoothly to 0 at the edge.
    public static float RadialAlpha(int x, int y, int size)
    {
        if (size < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "The size must be at least 2.");
        }

        float half = size / 2f;
        float dx = x + 0.5f - half;
        float dy = y + 0.5f - half;
        float distance = (float)Math.Sqrt(dx * dx + dy * dy) / half;
        float t = Clamp01(1f - distance);

        return t * t * (3f - 2f * t);
    }

    // 0 at the bottom row of the texture, 1 at the top row.
    public static float VerticalT(int y, int height)
    {
        if (height < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "The height must be at least 2.");
        }

        return Clamp01((float)y / (height - 1));
    }

    private static float Clamp01(float value)
    {
        if (float.IsNaN(value) || value < 0f)
        {
            return 0f;
        }

        return value > 1f ? 1f : value;
    }
}

public sealed class MoteField
{
    public const int MaxCount = 200;

    private const float MaxStep = 0.1f;

    private readonly float[] _x0;
    private readonly float[] _y;
    private readonly float[] _speed;
    private readonly float[] _phase;
    private readonly float[] _size;
    private readonly Random _random;
    private float _time;

    public int Count { get; }

    public MoteField(int count, int seed)
    {
        if (count < 0 || count > MaxCount)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "The count must be between 0 and " + MaxCount + ".");
        }

        Count = count;
        _random = new Random(seed);
        _x0 = new float[count];
        _y = new float[count];
        _speed = new float[count];
        _phase = new float[count];
        _size = new float[count];

        for (int i = 0; i < count; i++)
        {
            _x0[i] = (float)_random.NextDouble();
            _y[i] = (float)_random.NextDouble();
            _speed[i] = 0.015f + (float)_random.NextDouble() * 0.035f;
            _phase[i] = (float)(_random.NextDouble() * Math.PI * 2.0);
            _size[i] = 6f + (float)_random.NextDouble() * 12f;
        }
    }

    public void Step(float deltaSeconds)
    {
        if (float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        float dt = Math.Min(deltaSeconds, MaxStep);
        _time += dt;

        for (int i = 0; i < Count; i++)
        {
            _y[i] += _speed[i] * dt;

            if (_y[i] >= 1f)
            {
                _y[i] -= 1f;
                _x0[i] = (float)_random.NextDouble();
            }
        }
    }

    public float X(int index)
    {
        Check(index);
        float sway = 0.02f * (float)Math.Sin(_time * 0.5f + _phase[index]);
        return Math.Max(0f, Math.Min(0.999f, _x0[index] + sway));
    }

    public float Y(int index)
    {
        Check(index);
        return _y[index];
    }

    public float Size(int index)
    {
        Check(index);
        return _size[index];
    }

    public float Alpha(int index)
    {
        Check(index);
        return 0.08f + 0.22f * (0.5f + 0.5f * (float)Math.Sin(_time * 0.8f + _phase[index] * 2f));
    }

    private void Check(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "That mote does not exist.");
        }
    }
}