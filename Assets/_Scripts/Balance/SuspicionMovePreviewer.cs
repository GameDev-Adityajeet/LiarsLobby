using System;
using System.Threading.Tasks;

public sealed class SuspicionMovePreviewer : IMovePreviewer
{
    private readonly IJudge _judge;
    private readonly SuspicionCalculator _calculator;
    private readonly ILieLedgerReader _ledger;
    private readonly IMemorySnapshotSource _memory;
    private readonly IContentRepository<ClaimSO> _claims;

    public SuspicionMovePreviewer(
        IJudge judge,
        SuspicionCalculator calculator,
        ILieLedgerReader ledger,
        IMemorySnapshotSource memory = null,
        IContentRepository<ClaimSO> claims = null)
    {
        _judge = judge ?? throw new ArgumentNullException(nameof(judge));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        _memory = memory ?? new NullMemorySnapshotSource();
        _claims = claims;
    }

    public int PreviewDelta(GuardArchetypeSO guard, int attemptNumber, ClaimSO claim, TacticSO tactic)
    {
        GuardMemorySnapshot memory = _memory.GetSnapshot(guard.Id);
        if (tactic.ClearsGrudges)
        {
            memory = memory.WithoutGrudges();
        }

        JudgeInput input = new JudgeInput(
            guard,
            claim,
            tactic,
            string.Empty,
            attemptNumber,
            MemoryTagResolver.Resolve(memory, _claims),
            _ledger.UsedTags);

        Task<JudgeResult> task = _judge.JudgeAsync(input);

        if (!task.IsCompleted)
        {
            throw new InvalidOperationException("The previewer needs a judge that answers instantly.");
        }

        SuspicionContext context = new SuspicionContext(
            input,
            task.Result,
            _ledger.IsClaimUsed(claim),
            _ledger.ContradictsLedger(claim),
            memory);

        return _calculator.Calculate(context).Delta;
    }
}