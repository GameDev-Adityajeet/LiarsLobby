public sealed class PlausibilityRule : ISuspicionRule
{
    private readonly int _multiplier;

    public PlausibilityRule(int multiplier)
    {
        _multiplier = multiplier;
    }

    public bool TryEvaluate(SuspicionContext context, out SuspicionFactor factor)
    {
        int value = -(context.Result.Plausibility * _multiplier);
        return SuspicionFactor.TryCreate(SuspicionFactorType.Plausibility, value, out factor);
    }
}