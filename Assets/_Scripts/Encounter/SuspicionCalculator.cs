using System;
using System.Collections.Generic;

public sealed class SuspicionCalculator
{
    private readonly List<ISuspicionRule> _rules;

    public SuspicionCalculator(IEnumerable<ISuspicionRule> rules)
    {
        if (rules == null)
        {
            throw new ArgumentNullException(nameof(rules));
        }

        _rules = new List<ISuspicionRule>(rules);
    }

    public SuspicionChange Calculate(SuspicionContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        List<SuspicionFactor> factors = new List<SuspicionFactor>();

        foreach (ISuspicionRule rule in _rules)
        {
            if (rule.TryEvaluate(context, out SuspicionFactor factor))
            {
                factors.Add(factor);
            }
        }

        return new SuspicionChange(factors);
    }
}