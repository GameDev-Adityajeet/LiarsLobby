public sealed class FixedPlayerProgress : IPlayerProgress
{
    public int Rep { get; }

    public FixedPlayerProgress(int rep)
    {
        Rep = rep < 0 ? 0 : rep;
    }
}