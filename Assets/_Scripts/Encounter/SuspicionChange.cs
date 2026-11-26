using System.Collections.Generic;

public sealed class SuspicionChange
{
    public int Delta { get; }
    public IReadOnlyList<SuspicionFactor> Factors { get; }

    public SuspicionChange(IReadOnlyList<SuspicionFactor> factors)
    {
        List<SuspicionFactor> copy = new List<SuspicionFactor>();

        if (factors != null)
        {
            copy.AddRange(factors);
        }

        int total = 0;

        foreach (SuspicionFactor factor in copy)
        {
            total += factor.Value;
        }

        Delta = total;
        Factors = copy;
    }

    public bool Has(SuspicionFactorType type)
    {
        foreach (SuspicionFactor factor in Factors)
        {
            if (factor.Type == type)
            {
                return true;
            }
        }

        return false;
    }
}