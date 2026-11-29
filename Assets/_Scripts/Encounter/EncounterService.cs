using System;
using System.Threading;
using System.Threading.Tasks;

public sealed class EncounterService
{
    private readonly IJudge _judge;
    private readonly SuspicionCalculator _calculator;
    private readonly GateRules _rules;
    private readonly IGateOutcomeEvaluator _evaluator;
    private readonly IContentRepository<ClaimSO> _claims;
    private readonly IContentRepository<TacticSO> _tactics;
    private readonly ILieLedgerReader _ledger;
    private readonly IMemorySnapshotSource _memory;

    public event Action<GateAttemptOutcome> AttemptCompleted;

    public EncounterService(
        IJudge judge,
        SuspicionCalculator calculator,
        GateRules rules,
        IGateOutcomeEvaluator evaluator,
        IContentRepository<ClaimSO> claims,
        IContentRepository<TacticSO> tactics,
        ILieLedgerReader ledger,
        IMemorySnapshotSource memory = null)
    {
        _judge = judge ?? throw new ArgumentNullException(nameof(judge));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        _memory = memory ?? new NullMemorySnapshotSource();
    }

    public GateSession StartGate(GuardArchetypeSO guard)
    {
        if (guard == null)
        {
            throw new ArgumentNullException(nameof(guard));
        }

        return new GateSession(guard, guard.BaseSuspicion, _rules, _evaluator);
    }

    public async Task<GateAttemptOutcome> SubmitAsync(
        GateSession session,
        PlayerChoice choice,
        string freeText,
        CancellationToken cancellationToken = default(CancellationToken))
    {
        if (session == null)
        {
            throw new ArgumentNullException(nameof(session));
        }

        if (session.IsFinished)
        {
            throw new InvalidOperationException("This gate is already finished.");
        }

        if (!_claims.TryGet(choice.ClaimId, out ClaimSO claim))
        {
            throw new ArgumentException("Unknown claim id '" + choice.ClaimId + "'.", nameof(choice));
        }

        if (!_tactics.TryGet(choice.TacticId, out TacticSO tactic))
        {
            throw new ArgumentException("Unknown tactic id '" + choice.TacticId + "'.", nameof(choice));
        }

        GuardMemorySnapshot memory = _memory.GetSnapshot(session.Guard.Id);
        
        if (tactic.ClearsGrudges)
        {
            memory = memory.WithoutGrudges();
        }

        JudgeInput input = new JudgeInput(
            session.Guard,
            claim,
            tactic,
            freeText,
            session.NextAttemptNumber,
            MemoryTagResolver.Resolve(memory, _claims),
            _ledger.UsedTags);

        JudgeResult result = await _judge.JudgeAsync(input, cancellationToken);

        bool claimAlreadyUsed = _ledger.IsClaimUsed(claim);
        bool contradictsLedger = _ledger.ContradictsLedger(claim);

        SuspicionChange change = _calculator.Calculate(
            new SuspicionContext(input, result, claimAlreadyUsed, contradictsLedger, memory));

        GateEvaluation evaluation = session.ApplyAttempt(input, result, change);
        GateAttemptRecord record = session.Attempts[session.Attempts.Count - 1];

        GateAttemptOutcome outcome = new GateAttemptOutcome(result, change, record, evaluation);

        AttemptCompleted?.Invoke(outcome);

        return outcome;
    }
}