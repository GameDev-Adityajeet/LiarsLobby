using System;
using System.Threading.Tasks;

public sealed class SuspicionMovePreviewer : IMovePreviewer
{
    private readonly IJudge _judge;
    private readonly SuspicionCalculator _calculator;
    private readonly ILieLedgerReader _ledger;

    public SuspicionMovePreviewer(IJudge judge, SuspicionCalculator calculator, ILieLedgerReader ledger)
    {
        _judge = judge ?? throw new ArgumentNullException(nameof(judge));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
    }

    public int PreviewDelta(GuardArchetypeSO guard, int attemptNumber, ClaimSO claim, TacticSO tactic)
    {
        JudgeInput input = new JudgeInput(guard, claim, tactic, string.Empty, attemptNumber, null, _ledger.UsedTags);

        Task<JudgeResult> task = _judge.JudgeAsync(input);

        if (!task.IsCompleted)
        {
            throw new InvalidOperationException("The previewer needs a judge that answers instantly.");
        }

        SuspicionContext context = new SuspicionContext(
            input,
            task.Result,
            _ledger.IsClaimUsed(claim),
            _ledger.ContradictsLedger(claim));

        return _calculator.Calculate(context).Delta;
    }
}