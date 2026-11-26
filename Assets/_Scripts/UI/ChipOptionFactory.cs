using System.Collections.Generic;
using System.Linq;

public static class ChipOptionFactory
{
    public static List<ChipOption> FromClaims(IReadOnlyList<ClaimSO> claims, int playerRep)
    {
        List<ChipOption> options = new List<ChipOption>();

        if (claims == null)
        {
            return options;
        }

        foreach (ClaimSO claim in claims.Where(c => c != null).OrderBy(c => c.RequiredRep))
        {
            options.Add(Create(claim, claim.RequiredRep, playerRep));
        }

        return options;
    }

    public static List<ChipOption> FromTactics(IReadOnlyList<TacticSO> tactics, int playerRep)
    {
        List<ChipOption> options = new List<ChipOption>();

        if (tactics == null)
        {
            return options;
        }

        foreach (TacticSO tactic in tactics.Where(t => t != null).OrderBy(t => t.RequiredRep))
        {
            options.Add(Create(tactic, tactic.RequiredRep, playerRep));
        }

        return options;
    }

    private static ChipOption Create(ContentDefinitionSO item, int requiredRep, int playerRep)
    {
        bool locked = requiredRep > playerRep;
        string hint = locked ? requiredRep + " Rep" : string.Empty;

        return new ChipOption(item.Id, item.DisplayName, locked, hint);
    }
}