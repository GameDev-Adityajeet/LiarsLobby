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
                if (evaluation.Reason == GateOutcomeReason.MeterFilled)
                {
                    return "Your story fell apart completely.";
                }

                if (evaluation.Reason == GateOutcomeReason.TimedOut)
                {
                    return "You hesitated too long. They've had enough.";
                }

                return "They didn't buy it.";

            default:
                return string.Empty;
        }
    }
}