using System;

public sealed class SuspicionMeter
{
    public int Min { get; }
    public int Max { get; }
    public int Value { get; private set; }

    public bool IsAtMin => Value <= Min;
    public bool IsAtMax => Value >= Max;
    public float Normalized => (float)(Value - Min) / (Max - Min);

    public event Action<int, int> Changed;

    public SuspicionMeter(int min, int max, int startValue)
    {
        if (min >= max)
        {
            throw new ArgumentOutOfRangeException(nameof(min), "The minimum must be below the maximum.");
        }

        Min = min;
        Max = max;
        Value = Math.Clamp(startValue, min, max);
    }

    public void Apply(int delta)
    {
        int oldValue = Value;
        Value = Math.Clamp(Value + delta, Min, Max);

        if (Value != oldValue)
        {
            Changed?.Invoke(oldValue, Value);
        }
    }
}