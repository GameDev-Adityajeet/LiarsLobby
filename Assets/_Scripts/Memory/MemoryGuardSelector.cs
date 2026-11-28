using System;
using System.Collections.Generic;

public sealed class MemoryGuardSelector : IGuardSelector
{
    private readonly IGuardSelector _inner;
    private readonly IGuardMemoryReader _memory;

    public MemoryGuardSelector(IGuardSelector inner, IGuardMemoryReader memory)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
    }

    public IReadOnlyList<GuardArchetypeSO> Select(IReadOnlyList<GuardArchetypeSO> roster, int count)
    {
        if (roster == null)
        {
            throw new ArgumentNullException(nameof(roster));
        }

        List<GuardArchetypeSO> result = new List<GuardArchetypeSO>(_inner.Select(roster, count));

        if (result.Count == 0)
        {
            return result;
        }

        int remembered = result.FindIndex(HasMemory);

        if (remembered > 0)
        {
            GuardArchetypeSO first = result[0];
            result[0] = result[remembered];
            result[remembered] = first;
        }
        else if (remembered < 0)
        {
            foreach (GuardArchetypeSO candidate in roster)
            {
                if (HasMemory(candidate) && !result.Contains(candidate))
                {
                    result[0] = candidate;
                    break;
                }
            }
        }

        return result;
    }

    private bool HasMemory(GuardArchetypeSO guard)
    {
        return guard != null && _memory.TryGet(guard.Id, out GuardMemory memory);
    }
}