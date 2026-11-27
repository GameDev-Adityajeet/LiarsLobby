using System;

public sealed class GateAttemptOutcome
{
    public JudgeResult JudgeResult { get; }
    public SuspicionChange Change { get; }
    public GateAttemptRecord Record { get; }
    public GateEvaluation Evaluation { get; }

    public GateAttemptOutcome(
        JudgeResult judgeResult,
        SuspicionChange change,
        GateAttemptRecord record,
        GateEvaluation evaluation)
    {
        JudgeResult = judgeResult ?? throw new ArgumentNullException(nameof(judgeResult));
        Change = change ?? throw new ArgumentNullException(nameof(change));
        Record = record ?? throw new ArgumentNullException(nameof(record));
        Evaluation = evaluation;
    }
}