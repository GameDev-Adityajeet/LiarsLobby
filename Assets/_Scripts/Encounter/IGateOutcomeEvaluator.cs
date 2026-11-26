public interface IGateOutcomeEvaluator
{
    GateEvaluation Evaluate(int suspicion, int attemptsUsed);
}