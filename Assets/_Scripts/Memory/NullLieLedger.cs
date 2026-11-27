using System;
using System.Collections.Generic;

public sealed class NullLieLedger : ILieLedgerReader
{
    public IReadOnlyList<string> UsedTags => Array.Empty<string>();

    public bool IsClaimUsed(ClaimSO claim)
    {
        return false;
    }

    public bool ContradictsLedger(ClaimSO claim)
    {
        return false;
    }
}