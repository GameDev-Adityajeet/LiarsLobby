using System;

public sealed class StrikeCounter : IStrikeSource
{
    public int Max { get; }
    public int Count { get; private set; }
    public int Remaining => Max - Count;
    public bool IsOut => Count >= Max;

    public event Action<int> Changed;

    public StrikeCounter(int max)
    {
        if (max < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(max), "At least one strike must be allowed.");
        }

        Max = max;
    }

    public bool AddStrike()
    {
        if (IsOut)
        {
            return false;
        }

        Count++;
        Changed?.Invoke(Count);

        return true;
    }
}