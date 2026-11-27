public readonly struct RunReward
{
    public int Rep { get; }
    public int Favors { get; }
    public bool VaultBonus { get; }

    public RunReward(int rep, int favors, bool vaultBonus)
    {
        Rep = rep;
        Favors = favors;
        VaultBonus = vaultBonus;
    }
}