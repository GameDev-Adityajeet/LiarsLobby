using System;

public sealed class ConditionalRule : ISuspicionRule
{
    private readonly SuspicionFactorType _type;
    private readonly int _value;
    private readonly Func<SuspicionContext, bool> _condition;

    public ConditionalRule(SuspicionFactorType type, int value, Func<SuspicionContext, bool> condition)
    {
        _type = type;
        _value = value;
        _condition = condition ?? throw new ArgumentNullException(nameof(condition));
    }

    public bool TryEvaluate(SuspicionContext context, out SuspicionFactor factor)
    {
        if (!_condition(context))
        {
            factor = default;
            return false;
        }

        return SuspicionFactor.TryCreate(_type, _value, out factor);
    }
}