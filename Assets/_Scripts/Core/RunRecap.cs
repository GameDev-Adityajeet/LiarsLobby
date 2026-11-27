using System;
using System.Collections.Generic;

public sealed class RunRecap
{
    public string Title { get; }
    public string Subtitle { get; }
    public RunEndReason EndReason { get; }
    public bool VaultCracked { get; }
    public IReadOnlyList<GateRecap> Gates { get; }
    public IReadOnlyList<string> MemoryLines { get; }
    public RunReward Reward { get; }

    public RunRecap(
        string title,
        string subtitle,
        RunEndReason endReason,
        bool vaultCracked,
        IReadOnlyList<GateRecap> gates,
        IReadOnlyList<string> memoryLines,
        RunReward reward)
    {
        Title = title ?? string.Empty;
        Subtitle = subtitle ?? string.Empty;
        EndReason = endReason;
        VaultCracked = vaultCracked;
        Gates = new List<GateRecap>(gates ?? Array.Empty<GateRecap>());
        MemoryLines = new List<string>(memoryLines ?? Array.Empty<string>());
        Reward = reward;
    }
}