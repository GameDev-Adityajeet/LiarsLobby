using System;
using System.Collections.Generic;

public sealed class GuardMemorySnapshot
{
    public static GuardMemorySnapshot Empty { get; } = new GuardMemorySnapshot(false, null, null, null);

    public bool Respect { get; }
    public IReadOnlyList<string> ClaimIds { get; }
    public IReadOnlyList<string> FooledClaimIds { get; }
    public IReadOnlyList<string> TacticIds { get; }

    public GuardMemorySnapshot(
        bool respect,
        IReadOnlyList<string> claimIds,
        IReadOnlyList<string> fooledClaimIds,
        IReadOnlyList<string> tacticIds)
    {
        Respect = respect;
        ClaimIds = new List<string>(claimIds ?? Array.Empty<string>());
        FooledClaimIds = new List<string>(fooledClaimIds ?? Array.Empty<string>());
        TacticIds = new List<string>(tacticIds ?? Array.Empty<string>());
    }

    public static GuardMemorySnapshot From(GuardMemory memory)
    {
        if (memory == null)
        {
            return Empty;
        }

        return new GuardMemorySnapshot(memory.respect, memory.claimIds, memory.fooledClaimIds, memory.tacticIds);
    }

    public GuardMemorySnapshot WithoutGrudges()
    {
        return new GuardMemorySnapshot(false, ClaimIds, null, TacticIds);
    }
    
    public bool WasFooledWith(string claimId)
    {
        foreach (string id in FooledClaimIds)
        {
            if (id == claimId)
            {
                return true;
            }
        }

        return false;
    }

    public int CountTacticUses(string tacticId)
    {
        int count = 0;

        foreach (string id in TacticIds)
        {
            if (id == tacticId)
            {
                count++;
            }
        }

        return count;
    }
}

public interface IMemorySnapshotSource
{
    GuardMemorySnapshot GetSnapshot(string guardId);
}

public sealed class NullMemorySnapshotSource : IMemorySnapshotSource
{
    public GuardMemorySnapshot GetSnapshot(string guardId)
    {
        return GuardMemorySnapshot.Empty;
    }
}

public static class MemoryTagResolver
{
    public static IReadOnlyList<string> Resolve(GuardMemorySnapshot memory, IContentRepository<ClaimSO> claims)
    {
        List<string> tags = new List<string>();

        if (memory == null || claims == null)
        {
            return tags;
        }

        foreach (string id in memory.ClaimIds)
        {
            if (claims.TryGet(id, out ClaimSO claim)
                && !string.IsNullOrEmpty(claim.LedgerTag)
                && !tags.Contains(claim.LedgerTag))
            {
                tags.Add(claim.LedgerTag);
            }
        }

        return tags;
    }
}