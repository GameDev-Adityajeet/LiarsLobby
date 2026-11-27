public interface IThinkTimerReader
{
    float Duration { get; }
    float Remaining { get; }
    bool IsExpired { get; }
    bool IsLow { get; }
}