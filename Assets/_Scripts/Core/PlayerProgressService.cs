using System;

public interface IProgressWriter
{
    void RecordRun(RunSession run, RunReward reward);
}

public sealed class PlayerProgressService : IPlayerProgress, IProgressWriter
{
    private readonly ISaveService _save;

    public int Rep => _save.Data.rep;
    public int Favors => _save.Data.favors;
    public int RunsPlayed => _save.Data.runsPlayed;
    public int GatesPassed => _save.Data.gatesPassed;
    public int GatesCaught => _save.Data.gatesCaught;
    public int VaultsCracked => _save.Data.vaultsCracked;

    public event Action Changed;

    public PlayerProgressService(ISaveService save)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
    }

    public void RecordRun(RunSession run, RunReward reward)
    {
        if (run == null)
        {
            throw new ArgumentNullException(nameof(run));
        }

        if (run.Status != RunStatus.Completed)
        {
            throw new InvalidOperationException("The run is not over yet.");
        }

        if (reward.Rep < 0 || reward.Favors < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reward), "A reward cannot be negative.");
        }

        SaveData data = _save.Data;

        data.rep = Add(data.rep, reward.Rep);
        data.favors = Add(data.favors, reward.Favors);
        data.runsPlayed = Add(data.runsPlayed, 1);
        data.gatesPassed = Add(data.gatesPassed, run.PassedCount);
        data.gatesCaught = Add(data.gatesCaught, run.CaughtCount);
        data.vaultsCracked = Add(data.vaultsCracked, run.VaultCracked ? 1 : 0);

        _save.Save();
        Changed?.Invoke();
    }

    private static int Add(int current, int amount)
    {
        long total = (long)current + amount;
        return total > SaveData.MaxCounter ? SaveData.MaxCounter : (int)total;
    }
}

public sealed class BonusRepProgress : IPlayerProgress
{
    private readonly IPlayerProgress _inner;
    private readonly int _bonus;

    public int Rep
    {
        get
        {
            long total = (long)_inner.Rep + _bonus;
            return total > int.MaxValue ? int.MaxValue : (int)total;
        }
    }

    public BonusRepProgress(IPlayerProgress inner, int bonus)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _bonus = bonus < 0 ? 0 : bonus;
    }
}