using System;
using System.Collections.Generic;

public sealed class ShuffleGuardSelector : IGuardSelector
{
    private readonly Random _random;

    public ShuffleGuardSelector(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public IReadOnlyList<GuardArchetypeSO> Select(IReadOnlyList<GuardArchetypeSO> roster, int count)
    {
        if (roster == null)
        {
            throw new ArgumentNullException(nameof(roster));
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "The count cannot be negative.");
        }

        List<GuardArchetypeSO> pool = new List<GuardArchetypeSO>();

        foreach (GuardArchetypeSO guard in roster)
        {
            if (guard != null && !pool.Contains(guard))
            {
                pool.Add(guard);
            }
        }

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return pool.GetRange(0, Math.Min(count, pool.Count));
    }
}