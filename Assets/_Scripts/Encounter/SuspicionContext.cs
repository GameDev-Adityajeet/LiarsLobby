using System;

public sealed class SuspicionContext
{
    public JudgeInput Input { get; }
    public JudgeResult Result { get; }
    public bool ClaimAlreadyUsed { get; }
    public bool ContradictsLedger { get; }

    public GuardArchetypeSO Guard => Input.Guard;

    public SuspicionContext(
        JudgeInput input,
        JudgeResult result,
        bool claimAlreadyUsed,
        bool contradictsLedger)
    {
        Input = input ?? throw new ArgumentNullException(nameof(input));
        Result = result ?? throw new ArgumentNullException(nameof(result));
        ClaimAlreadyUsed = claimAlreadyUsed;
        ContradictsLedger = contradictsLedger;
    }
}