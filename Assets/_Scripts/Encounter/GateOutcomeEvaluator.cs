using System;

public sealed class GateOutcomeEvaluator : IGateOutcomeEvaluator
{
    private readonly GateRules _rules;

    public GateOutcomeEvaluator(GateRules rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public GateEvaluation Evaluate(int suspicion, int attemptsUsed)
    {
        if (suspicion <= _rules.PassThreshold)
        {
            return new GateEvaluation(GateOutcome.Passed, GateOutcomeReason.MeterEmptied);
        }

        if (suspicion >= _rules.CaughtThreshold)
        {
            return new GateEvaluation(GateOutcome.Caught, GateOutcomeReason.MeterFilled);
        }

        if (attemptsUsed >= _rules.MaxAttempts)
        {
            GateOutcome decision = suspicion < _rules.DecisionLine
                ? GateOutcome.Passed
                : GateOutcome.Caught;

            return new GateEvaluation(decision, GateOutcomeReason.GuardDecided);
        }

        return new GateEvaluation(GateOutcome.InProgress, GateOutcomeReason.None);
    }
}