using System;

public static class SaveKeys
{
    public const string PlayerSave = "liars_lobby.save";
    public const string CorruptSuffix = ".corrupt";
}

[Serializable]
public sealed class SaveData
{
    public const int CurrentVersion = 1;
    public const int MaxCounter = 999999;

    public int version = CurrentVersion;
    public int rep;
    public int favors;
    public int runsPlayed;
    public int gatesPassed;
    public int gatesCaught;
    public int vaultsCracked;

    public void Sanitize()
    {
        version = CurrentVersion;
        rep = Limit(rep);
        favors = Limit(favors);
        runsPlayed = Limit(runsPlayed);
        gatesPassed = Limit(gatesPassed);
        gatesCaught = Limit(gatesCaught);
        vaultsCracked = Limit(vaultsCracked);
    }

    private static int Limit(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > MaxCounter ? MaxCounter : value;
    }
}