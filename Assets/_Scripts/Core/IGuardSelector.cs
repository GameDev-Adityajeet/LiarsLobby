using System.Collections.Generic;

public interface IGuardSelector
{
    IReadOnlyList<GuardArchetypeSO> Select(IReadOnlyList<GuardArchetypeSO> roster, int count);
}