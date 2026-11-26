public readonly struct GateEvaluation
{
    public GateOutcome Outcome { get; }
    public GateOutcomeReason Reason { get; }
    public bool IsFinished => Outcome != GateOutcome.InProgress;

    public GateEvaluation(GateOutcome outcome, GateOutcomeReason reason)
    {
        Outcome = outcome;
        Reason = reason;
    }
}