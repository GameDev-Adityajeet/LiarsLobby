using System;
using System.Collections.Generic;

[Serializable]
public sealed class GuardMemory
{
    public const int MaxClaims = 6;
    public const int MaxTactics = 8;

    public string guardId = string.Empty;
    public int lastSeenDay;
    public bool respect;
    public bool lastGatePassed;
    public string lastClaimId = string.Empty;
    public List<string> claimIds = new List<string>();
    public List<string> fooledClaimIds = new List<string>();
    public List<string> tacticIds = new List<string>();

    public void Sanitize()
    {
        guardId = guardId ?? string.Empty;
        lastClaimId = lastClaimId ?? string.Empty;

        if (lastSeenDay < 0)
        {
            lastSeenDay = 0;
        }

        claimIds = CleanUnique(claimIds);
        fooledClaimIds = CleanUnique(fooledClaimIds);
        tacticIds = CleanRepeating(tacticIds);
    }

    private static List<string> CleanUnique(List<string> source)
    {
        List<string> clean = new List<string>();

        if (source != null)
        {
            foreach (string id in source)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                clean.Remove(id);
                clean.Add(id);
            }
        }

        while (clean.Count > MaxClaims)
        {
            clean.RemoveAt(0);
        }

        return clean;
    }

    private static List<string> CleanRepeating(List<string> source)
    {
        List<string> clean = new List<string>();

        if (source != null)
        {
            foreach (string id in source)
            {
                if (!string.IsNullOrWhiteSpace(id))
                {
                    clean.Add(id);
                }
            }
        }

        while (clean.Count > MaxTactics)
        {
            clean.RemoveAt(0);
        }

        return clean;
    }
}