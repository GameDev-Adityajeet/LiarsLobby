public static class GateVerdictDescriber
{
    public static string Describe(GateEvaluation evaluation)
    {
        switch (evaluation.Outcome)
        {
            case GateOutcome.Passed:
                return evaluation.Reason == GateOutcomeReason.MeterEmptied
                    ? "Their suspicion melted away. You're in."
                    : "They're not convinced, but they let you through.";

            case GateOutcome.Caught:
                return evaluation.Reason == GateOutcomeReason.MeterFilled
                    ? "Your story fell apart completely."
                    : "They didn't buy it.";

            default:
                return string.Empty;
        }
    }
}