using System;
using System.Collections.Generic;

public sealed class StrategyContext
{
    public GuardArchetypeSO Guard { get; }
    public int AttemptNumber { get; }
    public IReadOnlyList<ClaimSO> Claims { get; }
    public IReadOnlyList<TacticSO> Tactics { get; }
    public ILieLedgerReader Ledger { get; }
    public IMovePreviewer Previewer { get; }

    public StrategyContext(
        GuardArchetypeSO guard,
        int attemptNumber,
        IReadOnlyList<ClaimSO> claims,
        IReadOnlyList<TacticSO> tactics,
        ILieLedgerReader ledger,
        IMovePreviewer previewer)
    {
        Guard = guard ?? throw new ArgumentNullException(nameof(guard));
        Claims = claims ?? throw new ArgumentNullException(nameof(claims));
        Tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        Ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
        Previewer = previewer ?? throw new ArgumentNullException(nameof(previewer));
        AttemptNumber = Math.Max(1, attemptNumber);

        if (claims.Count == 0 || tactics.Count == 0)
        {
            throw new ArgumentException("A player needs at least one claim and one tactic to choose from.");
        }
    }
}