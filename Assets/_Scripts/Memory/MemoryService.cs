using System;
using System.Collections.Generic;

public interface IGuardMemoryReader
{
    bool TryGet(string guardId, out GuardMemory memory);
}

public interface IGuardMemoryWriter
{
    void RecordGate(GateSession gate);
}

public sealed class MemoryService : IGuardMemoryReader, IGuardMemoryWriter, IMemorySnapshotSource
{
    public const int DefaultDecayDays = 5;

    private readonly ISaveService _save;
    private readonly ISystemClock _clock;
    private readonly int _decayDays;

    public MemoryService(ISaveService save, ISystemClock clock, int decayDays)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        if (decayDays < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(decayDays), "Memories must last at least one day.");
        }

        _decayDays = decayDays;
    }

    public bool TryGet(string guardId, out GuardMemory memory)
    {
        memory = null;

        if (string.IsNullOrEmpty(guardId))
        {
            return false;
        }

        GuardMemory found = Find(_save.Data.guardMemories, guardId);

        if (found == null || IsExpired(found))
        {
            return false;
        }

        memory = found;
        return true;
    }

    public GuardMemorySnapshot GetSnapshot(string guardId)
    {
        return TryGet(guardId, out GuardMemory memory) ? GuardMemorySnapshot.From(memory) : GuardMemorySnapshot.Empty;
    }

    public void RecordGate(GateSession gate)
    {
        if (gate == null)
        {
            throw new ArgumentNullException(nameof(gate));
        }

        if (!gate.IsFinished)
        {
            throw new InvalidOperationException("The gate is not finished yet.");
        }

        string guardId = gate.Guard.Id;

        if (string.IsNullOrEmpty(guardId) || gate.Attempts.Count == 0)
        {
            return;
        }

        List<GuardMemory> memories = _save.Data.guardMemories;

        if (memories == null)
        {
            memories = new List<GuardMemory>();
            _save.Data.guardMemories = memories;
        }

        memories.RemoveAll(IsExpired);

        GuardMemory memory = Find(memories, guardId);

        if (memory == null)
        {
            memory = new GuardMemory { guardId = guardId };
            memories.Add(memory);
        }

        if (memory.tacticIds == null)
        {
            memory.tacticIds = new List<string>();
        }

        memory.lastSeenDay = _clock.Today;

        List<string> tacticsThisGate = new List<string>();

        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            Remember(memory.claimIds, attempt.Claim.Id);

            if (!tacticsThisGate.Contains(attempt.Tactic.Id))
            {
                tacticsThisGate.Add(attempt.Tactic.Id);
            }
        }

        foreach (string tacticId in tacticsThisGate)
        {
            memory.tacticIds.Add(tacticId);
        }

        while (memory.tacticIds.Count > GuardMemory.MaxTactics)
        {
            memory.tacticIds.RemoveAt(0);
        }

        ClaimSO lastClaim = gate.Attempts[gate.Attempts.Count - 1].Claim;
        bool passed = gate.Evaluation.Outcome == GateOutcome.Passed;

        memory.lastClaimId = lastClaim.Id;
        memory.lastGatePassed = passed;

        if (passed)
        {
            Remember(memory.fooledClaimIds, lastClaim.Id);
        }
        else
        {
            memory.respect = true;
        }
        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            if (attempt.Tactic.ClearsGrudges)
            {
                memory.respect = false;
                memory.fooledClaimIds.Clear();
                break;
            }
        }

        _save.Save();
    }

    private bool IsExpired(GuardMemory memory)
    {
        return _clock.Today - memory.lastSeenDay >= _decayDays;
    }

    private static GuardMemory Find(List<GuardMemory> memories, string guardId)
    {
        if (memories == null)
        {
            return null;
        }

        foreach (GuardMemory memory in memories)
        {
            if (memory != null && memory.guardId == guardId)
            {
                return memory;
            }
        }

        return null;
    }

    private static void Remember(List<string> list, string id)
    {
        list.Remove(id);
        list.Add(id);

        while (list.Count > GuardMemory.MaxClaims)
        {
            list.RemoveAt(0);
        }
    }
}