using System;
using System.Collections.Generic;

public sealed class StorytellerStrategy : IPlayerStrategy
{
    private readonly System.Random _random;

    public string Name => "Storyteller";

    public StorytellerStrategy(System.Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public PlayerChoice Choose(StrategyContext context)
    {
        List<ClaimSO> family = new List<ClaimSO>();

        foreach (ClaimSO claim in context.Claims)
        {
            if (!context.Ledger.ContradictsLedger(claim))
            {
                family.Add(claim);
            }
        }

        if (family.Count == 0)
        {
            family.AddRange(context.Claims);
        }

        List<ClaimSO> fresh = new List<ClaimSO>();

        foreach (ClaimSO claim in family)
        {
            if (!context.Ledger.IsClaimUsed(claim))
            {
                fresh.Add(claim);
            }
        }

        List<ClaimSO> pool = fresh.Count > 0 ? fresh : family;

        ClaimSO chosenClaim = pool[_random.Next(pool.Count)];
        TacticSO chosenTactic = context.Tactics[_random.Next(context.Tactics.Count)];

        return new PlayerChoice(chosenClaim.Id, chosenTactic.Id);
    }
}