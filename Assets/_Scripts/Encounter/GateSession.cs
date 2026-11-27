using System;
using System.Collections.Generic;

public sealed class GateSession
{
    private readonly GateRules _rules;
    private readonly IGateOutcomeEvaluator _evaluator;
    private readonly List<GateAttemptRecord> _attempts = new List<GateAttemptRecord>();

    public GuardArchetypeSO Guard { get; }
    public SuspicionMeter Meter { get; }
    public GateEvaluation Evaluation { get; private set; }

    public IReadOnlyList<GateAttemptRecord> Attempts => _attempts;
    public int AttemptsUsed => _attempts.Count;
    public int NextAttemptNumber => _attempts.Count + 1;
    public bool IsFinished => Evaluation.IsFinished;
    public int AttemptsRemaining => IsFinished ? 0 : _rules.MaxAttempts - _attempts.Count;

    public event Action<GateAttemptRecord> AttemptResolved;
    public event Action<GateEvaluation> Finished;

    public GateSession(
        GuardArchetypeSO guard,
        int startingSuspicion,
        GateRules rules,
        IGateOutcomeEvaluator evaluator)
    {
        Guard = guard ?? throw new ArgumentNullException(nameof(guard));
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));

        Meter = new SuspicionMeter(rules.PassThreshold, rules.CaughtThreshold, startingSuspicion);
        Evaluation = _evaluator.Evaluate(Meter.Value, 0);
    }

    public GateEvaluation ApplyAttempt(JudgeInput input, JudgeResult result, SuspicionChange change)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (result == null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        if (change == null)
        {
            throw new ArgumentNullException(nameof(change));
        }

        if (IsFinished)
        {
            throw new InvalidOperationException("This gate is already finished.");
        }

        if (input.Guard != Guard)
        {
            throw new ArgumentException("This attempt was judged for a different guard.", nameof(input));
        }

        int before = Meter.Value;
        Meter.Apply(change.Delta);

        GateAttemptRecord record = new GateAttemptRecord(
            NextAttemptNumber,
            input.Claim,
            input.Tactic,
            change,
            before,
            Meter.Value,
            result.GuardReply,
            result.TellHint);

        _attempts.Add(record);
        Evaluation = _evaluator.Evaluate(Meter.Value, _attempts.Count);

        AttemptResolved?.Invoke(record);

        if (Evaluation.IsFinished)
        {
            Finished?.Invoke(Evaluation);
        }

        return Evaluation;
    }
    
    public GateEvaluation Forfeit()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("This gate is already finished.");
        }

        Evaluation = new GateEvaluation(GateOutcome.Caught, GateOutcomeReason.TimedOut);
        Finished?.Invoke(Evaluation);

        return Evaluation;
    }
}