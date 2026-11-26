using System;

public sealed class GateRules
{
    public int MaxAttempts { get; }
    public int PassThreshold { get; }
    public int CaughtThreshold { get; }
    public int DecisionLine { get; }

    public GateRules(int maxAttempts, int passThreshold, int caughtThreshold, int decisionLine)
    {
        if (maxAttempts < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts), "A gate needs at least one attempt.");
        }

        if (passThreshold >= caughtThreshold)
        {
            throw new ArgumentOutOfRangeException(nameof(passThreshold), "The pass threshold must be below the caught threshold.");
        }

        if (decisionLine <= passThreshold || decisionLine >= caughtThreshold)
        {
            throw new ArgumentOutOfRangeException(nameof(decisionLine), "The decision line must sit between the two thresholds.");
        }

        MaxAttempts = maxAttempts;
        PassThreshold = passThreshold;
        CaughtThreshold = caughtThreshold;
        DecisionLine = decisionLine;
    }

    public static GateRules FromBalance(GameBalanceSO balance)
    {
        if (balance == null)
        {
            throw new ArgumentNullException(nameof(balance));
        }

        return new GateRules(
            balance.MaxAttempts,
            balance.PassThreshold,
            balance.CaughtThreshold,
            balance.DecisionLine);
    }
}