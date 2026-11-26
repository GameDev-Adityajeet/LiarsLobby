using System;

public sealed class GateAttemptRecord
{
    public int AttemptNumber { get; }
    public ClaimSO Claim { get; }
    public TacticSO Tactic { get; }
    public SuspicionChange Change { get; }
    public int SuspicionBefore { get; }
    public int SuspicionAfter { get; }
    public string GuardReply { get; }
    public string TellHint { get; }

    public GateAttemptRecord(
        int attemptNumber,
        ClaimSO claim,
        TacticSO tactic,
        SuspicionChange change,
        int suspicionBefore,
        int suspicionAfter,
        string guardReply,
        string tellHint)
    {
        AttemptNumber = attemptNumber;
        Claim = claim ?? throw new ArgumentNullException(nameof(claim));
        Tactic = tactic ?? throw new ArgumentNullException(nameof(tactic));
        Change = change ?? throw new ArgumentNullException(nameof(change));
        SuspicionBefore = suspicionBefore;
        SuspicionAfter = suspicionAfter;
        GuardReply = guardReply ?? string.Empty;
        TellHint = tellHint ?? string.Empty;
    }
}