using System;
using System.Collections.Generic;

public sealed class ExpertStrategy : IPlayerStrategy
{
    private readonly System.Random _random;

    public string Name => "Expert";

    public ExpertStrategy(System.Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public PlayerChoice Choose(StrategyContext context)
    {
        int best = int.MaxValue;
        List<PlayerChoice> bestChoices = new List<PlayerChoice>();

        foreach (ClaimSO claim in context.Claims)
        {
            foreach (TacticSO tactic in context.Tactics)
            {
                int delta = context.Previewer.PreviewDelta(context.Guard, context.AttemptNumber, claim, tactic);

                if (delta < best)
                {
                    best = delta;
                    bestChoices.Clear();
                    bestChoices.Add(new PlayerChoice(claim.Id, tactic.Id));
                }
                else if (delta == best)
                {
                    bestChoices.Add(new PlayerChoice(claim.Id, tactic.Id));
                }
            }
        }

        return bestChoices[_random.Next(bestChoices.Count)];
    }
}