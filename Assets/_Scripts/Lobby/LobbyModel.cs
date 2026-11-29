public sealed class LobbyModel
{
    public int Rep { get; }
    public int Favors { get; }
    public int RunsPlayed { get; }
    public int GatesPassed { get; }
    public int GatesCaught { get; }
    public int VaultsCracked { get; }
    public int RememberingGuards { get; }
    public string NextUnlock { get; }
    public GuardArchetypeSO WantedGuard { get; }
    public string WantedLine { get; }

    public LobbyModel(
        int rep,
        int favors,
        int runsPlayed,
        int gatesPassed,
        int gatesCaught,
        int vaultsCracked,
        int rememberingGuards,
        string nextUnlock,
        GuardArchetypeSO wantedGuard,
        string wantedLine)
    {
        Rep = rep;
        Favors = favors;
        RunsPlayed = runsPlayed;
        GatesPassed = gatesPassed;
        GatesCaught = gatesCaught;
        VaultsCracked = vaultsCracked;
        RememberingGuards = rememberingGuards;
        NextUnlock = nextUnlock ?? string.Empty;
        WantedGuard = wantedGuard;
        WantedLine = wantedLine ?? string.Empty;
    }
}