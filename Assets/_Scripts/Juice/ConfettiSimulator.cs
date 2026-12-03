using System;

public sealed class ConfettiSimulator
{
    public const float Gravity = -1400f;
    public const float LifeSeconds = 2.4f;
    public const float FadeSeconds = 0.5f;
    public const int ColorCount = 5;

    private const float MaxStep = 0.1f;
    private const float Drag = 0.6f;

    private readonly float[] _x;
    private readonly float[] _y;
    private readonly float[] _vx;
    private readonly float[] _vy;
    private readonly float[] _rotation;
    private readonly float[] _rotationSpeed;
    private readonly float[] _age;
    private readonly int[] _color;
    private readonly bool[] _active;

    public int Capacity { get; }

    public int ActiveCount
    {
        get
        {
            int count = 0;

            for (int i = 0; i < Capacity; i++)
            {
                if (_active[i])
                {
                    count++;
                }
            }

            return count;
        }
    }

    public ConfettiSimulator(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "At least one piece is needed.");
        }

        Capacity = capacity;
        _x = new float[capacity];
        _y = new float[capacity];
        _vx = new float[capacity];
        _vy = new float[capacity];
        _rotation = new float[capacity];
        _rotationSpeed = new float[capacity];
        _age = new float[capacity];
        _color = new int[capacity];
        _active = new bool[capacity];
    }

    public void Burst(int count, float originX, float originY, int seed)
    {
        System.Random random = new System.Random(seed);
        int spawned = 0;

        for (int i = 0; i < Capacity && spawned < count; i++)
        {
            if (_active[i])
            {
                continue;
            }

            double angle = (270.0 + (random.NextDouble() * 150.0 - 75.0)) * Math.PI / 180.0;
            float speed = 300f + (float)random.NextDouble() * 600f;

            _x[i] = originX + (float)(random.NextDouble() * 120.0 - 60.0);
            _y[i] = originY;
            _vx[i] = (float)Math.Cos(angle) * speed;
            _vy[i] = (float)Math.Sin(angle) * speed;
            _rotation[i] = (float)(random.NextDouble() * 360.0);
            _rotationSpeed[i] = (float)(random.NextDouble() * 720.0 - 360.0);
            _age[i] = 0f;
            _color[i] = random.Next(ColorCount);
            _active[i] = true;

            spawned++;
        }
    }

    public void Step(float deltaSeconds)
    {
        if (float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        float dt = Math.Min(deltaSeconds, MaxStep);

        for (int i = 0; i < Capacity; i++)
        {
            if (!_active[i])
            {
                continue;
            }

            _age[i] += dt;

            if (_age[i] >= LifeSeconds)
            {
                _active[i] = false;
                continue;
            }

            _vy[i] += Gravity * dt;
            _vx[i] *= Math.Max(0f, 1f - Drag * dt);
            _x[i] += _vx[i] * dt;
            _y[i] += _vy[i] * dt;
            _rotation[i] += _rotationSpeed[i] * dt;
        }
    }

    public bool IsActive(int index)
    {
        Check(index);
        return _active[index];
    }

    public float X(int index)
    {
        Check(index);
        return _x[index];
    }

    public float Y(int index)
    {
        Check(index);
        return _y[index];
    }

    public float Rotation(int index)
    {
        Check(index);
        return _rotation[index];
    }

    public int ColorIndex(int index)
    {
        Check(index);
        return _color[index];
    }

    public float Alpha(int index)
    {
        Check(index);

        float remaining = LifeSeconds - _age[index];

        if (remaining >= FadeSeconds)
        {
            return 1f;
        }

        return Math.Max(0f, remaining / FadeSeconds);
    }

    private void Check(int index)
    {
        if (index < 0 || index >= Capacity)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "That piece does not exist.");
        }
    }
}