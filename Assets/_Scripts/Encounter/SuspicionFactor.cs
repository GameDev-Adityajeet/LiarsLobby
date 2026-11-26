public readonly struct SuspicionFactor
{
    public SuspicionFactorType Type { get; }
    public int Value { get; }

    public SuspicionFactor(SuspicionFactorType type, int value)
    {
        Type = type;
        Value = value;
    }

    public static bool TryCreate(SuspicionFactorType type, int value, out SuspicionFactor factor)
    {
        if (value == 0)
        {
            factor = default;
            return false;
        }

        factor = new SuspicionFactor(type, value);
        return true;
    }
}