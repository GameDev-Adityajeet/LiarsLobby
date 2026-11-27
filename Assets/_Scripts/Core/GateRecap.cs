using UnityEngine;

public sealed class GateRecap
{
    public string GuardName { get; }
    public Color GuardColor { get; }
    public GateRecapStatus Status { get; }
    public string Reason { get; }
    public string MemoryLine { get; }

    public GateRecap(string guardName, Color guardColor, GateRecapStatus status, string reason, string memoryLine)
    {
        GuardName = guardName ?? string.Empty;
        GuardColor = guardColor;
        Status = status;
        Reason = reason ?? string.Empty;
        MemoryLine = memoryLine ?? string.Empty;
    }

    public static GateRecap NotReached(string guardName, Color guardColor)
    {
        return new GateRecap(guardName, guardColor, GateRecapStatus.NotReached, "not reached", string.Empty);
    }
}