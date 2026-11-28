using System;

public sealed class OneTrickStrategy : IPlayerStrategy
{
    private readonly string _claimId;
    private readonly string _tacticId;

    public string Name => "One-Trick";

    public OneTrickStrategy(string claimId, string tacticId)
    {
        _claimId = claimId ?? throw new ArgumentNullException(nameof(claimId));
        _tacticId = tacticId ?? throw new ArgumentNullException(nameof(tacticId));
    }

    public PlayerChoice Choose(StrategyContext context)
    {
        string claimId = context.Claims[0].Id;
        string tacticId = context.Tactics[0].Id;

        foreach (ClaimSO claim in context.Claims)
        {
            if (claim.Id == _claimId)
            {
                claimId = claim.Id;
                break;
            }
        }

        foreach (TacticSO tactic in context.Tactics)
        {
            if (tactic.Id == _tacticId)
            {
                tacticId = tactic.Id;
                break;
            }
        }

        return new PlayerChoice(claimId, tacticId);
    }
}