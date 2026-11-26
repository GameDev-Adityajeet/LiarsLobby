using System;
using System.Collections.Generic;

public sealed class JudgeInput
{
    public const int MaxFreeTextLength = 80;

    public GuardArchetypeSO Guard { get; }
    public ClaimSO Claim { get; }
    public TacticSO Tactic { get; }
    public string FreeText { get; }
    public int AttemptNumber { get; }
    public IReadOnlyList<string> RememberedLedgerTags { get; }
    public IReadOnlyList<string> RunLedgerTags { get; }

    public bool HasFreeText => FreeText.Length > 0;

    public JudgeInput(
        GuardArchetypeSO guard,
        ClaimSO claim,
        TacticSO tactic,
        string freeText,
        int attemptNumber,
        IReadOnlyList<string> rememberedLedgerTags,
        IReadOnlyList<string> runLedgerTags)
    {
        Guard = guard ?? throw new ArgumentNullException(nameof(guard));
        Claim = claim ?? throw new ArgumentNullException(nameof(claim));
        Tactic = tactic ?? throw new ArgumentNullException(nameof(tactic));

        FreeText = TextLimiter.Clean(freeText, MaxFreeTextLength);
        AttemptNumber = Math.Max(1, attemptNumber);

        RememberedLedgerTags = new List<string>(rememberedLedgerTags ?? Array.Empty<string>());
        RunLedgerTags = new List<string>(runLedgerTags ?? Array.Empty<string>());
    }
}