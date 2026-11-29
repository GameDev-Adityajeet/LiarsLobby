using System;
using System.Collections.Generic;

[Serializable]
public sealed class GuardFileEntry
{
    public const int MaxKnown = 12;

    public string guardId = string.Empty;
    public int timesMet;
    public int gatesPassed;
    public int gatesCaught;
    public List<string> weakIds = new List<string>();
    public List<string> resistIds = new List<string>();

    public void Sanitize()
    {
        guardId = guardId ?? string.Empty;
        timesMet = Limit(timesMet);
        gatesPassed = Limit(gatesPassed);
        gatesCaught = Limit(gatesCaught);
        weakIds = CleanIds(weakIds);
        resistIds = CleanIds(resistIds);
    }

    private static int Limit(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > SaveData.MaxCounter ? SaveData.MaxCounter : value;
    }

    private static List<string> CleanIds(List<string> source)
    {
        List<string> clean = new List<string>();

        if (source != null)
        {
            foreach (string id in source)
            {
                if (!string.IsNullOrWhiteSpace(id) && !clean.Contains(id) && clean.Count < MaxKnown)
                {
                    clean.Add(id);
                }
            }
        }

        return clean;
    }
}

public interface ICaseFileReader
{
    bool TryGet(string guardId, out GuardFileEntry entry);
}

public interface ICaseFileWriter
{
    void RecordGate(GateSession gate);
}

public sealed class CaseFileService : ICaseFileReader, ICaseFileWriter
{
    public const string TacticPrefix = "tactic:";
    public const string ClaimPrefix = "claim:";

    private readonly ISaveService _save;

    public CaseFileService(ISaveService save)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
    }

    public bool TryGet(string guardId, out GuardFileEntry entry)
    {
        entry = Find(_save.Data.caseFiles, guardId);
        return entry != null;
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

        if (string.IsNullOrEmpty(guardId))
        {
            return;
        }

        List<GuardFileEntry> files = _save.Data.caseFiles;

        if (files == null)
        {
            files = new List<GuardFileEntry>();
            _save.Data.caseFiles = files;
        }

        GuardFileEntry entry = Find(files, guardId);

        if (entry == null)
        {
            entry = new GuardFileEntry { guardId = guardId };
            files.Add(entry);
        }

        entry.timesMet++;

        if (gate.Evaluation.Outcome == GateOutcome.Passed)
        {
            entry.gatesPassed++;
        }
        else
        {
            entry.gatesCaught++;
        }

        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            Discover(gate.Guard, attempt, entry);
        }

        _save.Save();
    }

    private static void Discover(GuardArchetypeSO guard, GateAttemptRecord attempt, GuardFileEntry entry)
    {
        if (guard.IsWeakTo(attempt.Tactic, null))
        {
            AddKnown(entry.weakIds, TacticPrefix + attempt.Tactic.Id);
        }

        if (guard.IsWeakTo(null, attempt.Claim))
        {
            AddKnown(entry.weakIds, ClaimPrefix + attempt.Claim.Id);
        }

        if (guard.Resists(attempt.Tactic, null))
        {
            AddKnown(entry.resistIds, TacticPrefix + attempt.Tactic.Id);
        }

        if (guard.Resists(null, attempt.Claim))
        {
            AddKnown(entry.resistIds, ClaimPrefix + attempt.Claim.Id);
        }
    }

    private static void AddKnown(List<string> list, string id)
    {
        if (!list.Contains(id) && list.Count < GuardFileEntry.MaxKnown)
        {
            list.Add(id);
        }
    }

    private static GuardFileEntry Find(List<GuardFileEntry> files, string guardId)
    {
        if (files == null || string.IsNullOrEmpty(guardId))
        {
            return null;
        }

        foreach (GuardFileEntry entry in files)
        {
            if (entry != null && entry.guardId == guardId)
            {
                return entry;
            }
        }

        return null;
    }
}