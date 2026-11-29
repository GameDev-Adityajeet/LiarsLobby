public sealed class SimulationResult
{
    public PlayerRole Role { get; }
    public string ProfileName { get; }
    public int Rep { get; }
    public int Runs { get; }
    public int GatesPlayed { get; }
    public int GatesPassed { get; }
    public int VaultRuns { get; }
    public int BustedRuns { get; }
    public bool WithMemory { get; }

    public double GatePassPercent => GatesPlayed == 0 ? 0.0 : 100.0 * GatesPassed / GatesPlayed;
    public double VaultPercent => Runs == 0 ? 0.0 : 100.0 * VaultRuns / Runs;
    public double BustedPercent => Runs == 0 ? 0.0 : 100.0 * BustedRuns / Runs;

    public SimulationResult(
        PlayerRole role,
        string profileName,
        int rep,
        int runs,
        int gatesPlayed,
        int gatesPassed,
        int vaultRuns,
        int bustedRuns,
        bool withMemory = false)
    {
        Role = role;
        ProfileName = profileName ?? string.Empty;
        Rep = rep;
        Runs = runs;
        GatesPlayed = gatesPlayed;
        GatesPassed = gatesPassed;
        VaultRuns = vaultRuns;
        BustedRuns = bustedRuns;
        WithMemory = withMemory;
    }
}