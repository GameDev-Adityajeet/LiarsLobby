using System;

public static class GateReasonDescriber
{
    public static string Describe(GateSession gate)
    {
        if (gate == null)
        {
            throw new ArgumentNullException(nameof(gate));
        }

        if (!gate.IsFinished)
        {
            throw new ArgumentException("That gate is not finished yet.", nameof(gate));
        }

        GateEvaluation evaluation = gate.Evaluation;

        if (evaluation.Outcome == GateOutcome.Passed)
        {
            return AnyAttemptHas(gate, SuspicionFactorType.WeaknessHit)
                ? "found their weak spot"
                : "story held up";
        }

        if (evaluation.Reason == GateOutcomeReason.TimedOut)
        {
            return "ran out of time";
        }

        if (AnyAttemptHas(gate, SuspicionFactorType.MemoryContradiction))
        {
            return "contradicted what they remember";
        }

        if (AnyAttemptHas(gate, SuspicionFactorType.LedgerContradiction))
        {
            return "changed your story";
        }

        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            if (attempt.Change.Has(SuspicionFactorType.ClaimReused))
            {
                return "reused \"" + attempt.Claim.DisplayName.ToLowerInvariant() + "\"";
            }
        }

        if (AnyAttemptHas(gate, SuspicionFactorType.Embarrassed))
        {
            return "they remembered that lie";
        }

        if (AnyAttemptHas(gate, SuspicionFactorType.TacticRepeated))
        {
            return "same trick as last time";
        }

        if (AnyAttemptHas(gate, SuspicionFactorType.ResistanceHit))
        {
            return "hit a nerve";
        }

        return "story didn't hold up";
    }

    private static bool AnyAttemptHas(GateSession gate, SuspicionFactorType type)
    {
        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            if (attempt.Change.Has(type))
            {
                return true;
            }
        }

        return false;
    }
}