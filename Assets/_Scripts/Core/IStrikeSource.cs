using System;

public interface IStrikeSource
{
    int Max { get; }
    int Count { get; }
    int Remaining { get; }
    bool IsOut { get; }

    event Action<int> Changed;
}