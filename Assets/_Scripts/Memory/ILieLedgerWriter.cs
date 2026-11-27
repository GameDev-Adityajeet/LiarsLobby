public interface ILieLedgerWriter
{
    void Record(ClaimSO claim);
    void Reset();
}