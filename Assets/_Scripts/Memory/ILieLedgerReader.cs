using System.Collections.Generic;

public interface ILieLedgerReader
{
    IReadOnlyList<string> UsedTags { get; }
    bool IsClaimUsed(ClaimSO claim);
    bool ContradictsLedger(ClaimSO claim);
}