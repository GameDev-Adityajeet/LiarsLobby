using System;
using System.Collections.Generic;

public static class SaveKeys
{
    public const string PlayerSave = "liars_lobby.save";
    public const string CorruptSuffix = ".corrupt";
}

[Serializable]
public sealed class SaveData
{
    public const int CurrentVersion = 1;
    public const int MaxCounter = 999999;
    public const int MaxGuardMemories = 64;
    public const int MaxCaseFiles = 32;

    public int version = CurrentVersion;
    public int rep;
    public int favors;
    public int runsPlayed;
    public int gatesPassed;
    public int gatesCaught;
    public int vaultsCracked;
    public int lastDailyDay;
    public int dailyStreak;
    public int bestDailyStreak;
    public int sfxPercent = 80;
    public int musicPercent = 35;
    public bool audioMuted;
    public bool tutorialDone;
    public int freeTextDay;
    public int freeTextUsedToday;
    public int freeTextBonusToday;
    public List<GuardMemory> guardMemories = new List<GuardMemory>();
    public List<GuardFileEntry> caseFiles = new List<GuardFileEntry>();

    public void Sanitize()
    {
        version = CurrentVersion;
        rep = Limit(rep);
        favors = Limit(favors);
        runsPlayed = Limit(runsPlayed);
        gatesPassed = Limit(gatesPassed);
        gatesCaught = Limit(gatesCaught);
        vaultsCracked = Limit(vaultsCracked);
        lastDailyDay = Limit(lastDailyDay);
        dailyStreak = Limit(dailyStreak);
        bestDailyStreak = Limit(bestDailyStreak);
        sfxPercent = Percent(sfxPercent);
        musicPercent = Percent(musicPercent);
        guardMemories = CleanMemories(guardMemories);
        caseFiles = CleanFiles(caseFiles);
    }

    private static int Percent(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > 100 ? 100 : value;
    }

    private static int Limit(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > MaxCounter ? MaxCounter : value;
    }

    private static List<GuardFileEntry> CleanFiles(List<GuardFileEntry> source)
    {
        List<GuardFileEntry> clean = new List<GuardFileEntry>();
        HashSet<string> seen = new HashSet<string>();

        if (source == null)
        {
            return clean;
        }

        foreach (GuardFileEntry entry in source)
        {
            if (entry == null)
            {
                continue;
            }

            entry.Sanitize();

            if (string.IsNullOrWhiteSpace(entry.guardId) || !seen.Add(entry.guardId))
            {
                continue;
            }

            clean.Add(entry);

            if (clean.Count >= MaxCaseFiles)
            {
                break;
            }
        }

        return clean;
    }

    private static List<GuardMemory> CleanMemories(List<GuardMemory> source)
    {
        List<GuardMemory> clean = new List<GuardMemory>();
        HashSet<string> seen = new HashSet<string>();

        if (source == null)
        {
            return clean;
        }

        foreach (GuardMemory memory in source)
        {
            if (memory == null)
            {
                continue;
            }

            memory.Sanitize();

            if (string.IsNullOrWhiteSpace(memory.guardId) || !seen.Add(memory.guardId))
            {
                continue;
            }

            clean.Add(memory);

            if (clean.Count >= MaxGuardMemories)
            {
                break;
            }
        }

        return clean;
    }
}