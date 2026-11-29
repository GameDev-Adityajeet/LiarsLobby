using System;

public static class NextUnlockFinder
{
    public static string Find(int rep, IContentRepository<ClaimSO> claims, IContentRepository<TacticSO> tactics)
    {
        if (claims == null)
        {
            throw new ArgumentNullException(nameof(claims));
        }

        if (tactics == null)
        {
            throw new ArgumentNullException(nameof(tactics));
        }

        string bestName = string.Empty;
        int bestRep = int.MaxValue;

        foreach (ClaimSO claim in claims.All)
        {
            if (claim != null && claim.RequiredRep > rep && claim.RequiredRep < bestRep)
            {
                bestRep = claim.RequiredRep;
                bestName = claim.DisplayName;
            }
        }

        foreach (TacticSO tactic in tactics.All)
        {
            if (tactic != null && tactic.RequiredRep > rep && tactic.RequiredRep < bestRep)
            {
                bestRep = tactic.RequiredRep;
                bestName = tactic.DisplayName;
            }
        }

        return bestRep == int.MaxValue ? string.Empty : bestName + " at " + bestRep + " Rep";
    }
}