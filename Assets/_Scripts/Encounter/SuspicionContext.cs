using System;

public sealed class SuspicionContext
{
    public JudgeInput Input { get; }
    public JudgeResult Result { get; }
    public bool ClaimAlreadyUsed { get; }
    public bool ContradictsLedger { get; }
    public GuardMemorySnapshot Memory { get; }

    public GuardArchetypeSO Guard => Input.Guard;

    public SuspicionContext(
        JudgeInput input,
        JudgeResult result,
        bool claimAlreadyUsed,
        bool contradictsLedger)
        : this(input, result, claimAlreadyUsed, contradictsLedger, null)
    {
    }

    public SuspicionContext(
        JudgeInput input,
        JudgeResult result,
        bool claimAlreadyUsed,
        bool contradictsLedger,
        GuardMemorySnapshot memory)
    {
        Input = input ?? throw new ArgumentNullException(nameof(input));
        Result = result ?? throw new ArgumentNullException(nameof(result));
        ClaimAlreadyUsed = claimAlreadyUsed;
        ContradictsLedger = contradictsLedger;
        Memory = memory ?? GuardMemorySnapshot.Empty;
    }
}