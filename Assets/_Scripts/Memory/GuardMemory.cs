using System;
using System.Collections.Generic;

[Serializable]
public sealed class GuardMemory
{
    public const int MaxClaims = 6;

    public string guardId = string.Empty;
    public int lastSeenDay;
    public bool respect;
    public bool lastGatePassed;
    public string lastClaimId = string.Empty;
    public List<string> claimIds = new List<string>();
    public List<string> fooledClaimIds = new List<string>();

    public void Sanitize()
    {
        guardId = guardId ?? string.Empty;
        lastClaimId = lastClaimId ?? string.Empty;

        if (lastSeenDay < 0)
        {
            lastSeenDay = 0;
        }

        claimIds = CleanList(claimIds);
        fooledClaimIds = CleanList(fooledClaimIds);
    }

    private static List<string> CleanList(List<string> source)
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
}