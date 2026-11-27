using System;

public sealed class RunRewardCalculator : IRunRewardCalculator
{
    private readonly int _repPerPass;
    private readonly int _favorsPerPass;
    private readonly int _vaultBonusRep;
    private readonly int _vaultBonusFavors;

    public RunRewardCalculator(int repPerPass, int favorsPerPass, int vaultBonusRep, int vaultBonusFavors)
    {
        if (repPerPass < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(repPerPass), "Rewards cannot be negative.");
        }

        if (favorsPerPass < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(favorsPerPass), "Rewards cannot be negative.");
        }

        if (vaultBonusRep < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(vaultBonusRep), "Rewards cannot be negative.");
        }

        if (vaultBonusFavors < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(vaultBonusFavors), "Rewards cannot be negative.");
        }

        _repPerPass = repPerPass;
        _favorsPerPass = favorsPerPass;
        _vaultBonusRep = vaultBonusRep;
        _vaultBonusFavors = vaultBonusFavors;
    }

    public RunReward Calculate(RunSession run)
    {
        if (run == null)
        {
            throw new ArgumentNullException(nameof(run));
        }

        if (run.Status != RunStatus.Completed)
        {
            throw new InvalidOperationException("The run is not over yet.");
        }

        int passed = run.PassedCount;
        int rep = passed * _repPerPass;
        int favors = passed * _favorsPerPass;
        bool vault = run.VaultCracked;

        if (vault)
        {
            rep += _vaultBonusRep;
            favors += _vaultBonusFavors;
        }

        return new RunReward(rep, favors, vault);
    }
}