using System;

public sealed class TacticRepeatRule : ISuspicionRule
{
    private readonly int _plausibilityMultiplier;
    private readonly int _weaknessBonus;
    private readonly int _decayPercent;
    private readonly int _maxRepeats;

    public TacticRepeatRule(int plausibilityMultiplier, int weaknessBonus, int decayPercent, int maxRepeats)
    {
        _plausibilityMultiplier = plausibilityMultiplier;
        _weaknessBonus = weaknessBonus;
        _decayPercent = decayPercent;
        _maxRepeats = maxRepeats;
    }

    public bool TryEvaluate(SuspicionContext context, out SuspicionFactor factor)
    {
        int repeats = Math.Min(context.Memory.CountTacticUses(context.Input.Tactic.Id), _maxRepeats);

        if (repeats <= 0 || _decayPercent <= 0)
        {
            factor = default(SuspicionFactor);
            return false;
        }

        int helpful = context.Result.Plausibility * _plausibilityMultiplier;

        if (context.Guard.IsWeakTo(context.Input.Tactic, null))
        {
            helpful += _weaknessBonus;
        }

        double fraction = Math.Min(1.0, _decayPercent * repeats / 100.0);
        int penalty = (int)Math.Round(helpful * fraction, MidpointRounding.AwayFromZero);

        return SuspicionFactor.TryCreate(SuspicionFactorType.TacticRepeated, penalty, out factor);
    }
}