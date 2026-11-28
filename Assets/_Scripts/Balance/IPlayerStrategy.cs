public interface IPlayerStrategy
{
    string Name { get; }
    PlayerChoice Choose(StrategyContext context);
}