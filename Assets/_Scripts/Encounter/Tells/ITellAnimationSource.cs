public interface ITellAnimationSource
{
    ITellAnimation Idle { get; }
    ITellAnimation Get(TellType type);
}