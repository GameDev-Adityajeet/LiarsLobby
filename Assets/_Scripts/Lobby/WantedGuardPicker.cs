using System;
using System.Collections.Generic;

public static class WantedGuardPicker
{
    public static GuardArchetypeSO Pick(IReadOnlyList<GuardArchetypeSO> roster, IGuardMemoryReader memory)
    {
        if (roster == null)
        {
            throw new ArgumentNullException(nameof(roster));
        }

        if (memory == null)
        {
            throw new ArgumentNullException(nameof(memory));
        }

        GuardArchetypeSO best = null;
        GuardMemory bestMemory = null;

        foreach (GuardArchetypeSO guard in roster)
        {
            if (guard == null || !memory.TryGet(guard.Id, out GuardMemory current))
            {
                continue;
            }

            if (best == null || IsBetter(current, bestMemory))
            {
                best = guard;
                bestMemory = current;
            }
        }

        return best;
    }

    private static bool IsBetter(GuardMemory candidate, GuardMemory current)
    {
        if (candidate.respect != current.respect)
        {
            return candidate.respect;
        }

        return candidate.lastSeenDay > current.lastSeenDay;
    }
}