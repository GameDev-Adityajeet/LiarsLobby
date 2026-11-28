using System;

public sealed class RandomStrategy : IPlayerStrategy
{
    private readonly System.Random _random;

    public string Name => "Random";

    public RandomStrategy(System.Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public PlayerChoice Choose(StrategyContext context)
    {
        ClaimSO claim = context.Claims[_random.Next(context.Claims.Count)];
        TacticSO tactic = context.Tactics[_random.Next(context.Tactics.Count)];

        return new PlayerChoice(claim.Id, tactic.Id);
    }
}