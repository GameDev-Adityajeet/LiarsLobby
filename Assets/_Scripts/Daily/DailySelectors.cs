using System;
using System.Collections.Generic;

public sealed class DailyGuardSelector : IGuardSelector
{
    private readonly int _seed;

    public DailyGuardSelector(int seed)
    {
        _seed = seed;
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

        uint state = unchecked((uint)_seed);

        if (state == 0)
        {
            state = 0x9E3779B9;
        }

        for (int i = pool.Count - 1; i > 0; i--)
        {
            state = NextState(state);
            int j = (int)(state % (uint)(i + 1));

            GuardArchetypeSO swap = pool[i];
            pool[i] = pool[j];
            pool[j] = swap;
        }

        return pool.GetRange(0, Math.Min(count, pool.Count));
    }

    private static uint NextState(uint state)
    {
        unchecked
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
        }

        return state;
    }
}

public sealed class OneShotGuardSelector : IGuardSelector
{
    private readonly IGuardSelector _first;
    private readonly IGuardSelector _rest;
    private bool _firstUsed;

    public OneShotGuardSelector(IGuardSelector first, IGuardSelector rest)
    {
        _first = first ?? throw new ArgumentNullException(nameof(first));
        _rest = rest ?? throw new ArgumentNullException(nameof(rest));
    }

    public IReadOnlyList<GuardArchetypeSO> Select(IReadOnlyList<GuardArchetypeSO> roster, int count)
    {
        if (_firstUsed)
        {
            return _rest.Select(roster, count);
        }

        _firstUsed = true;
        return _first.Select(roster, count);
    }
}