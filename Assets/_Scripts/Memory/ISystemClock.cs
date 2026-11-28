using System;

public interface ISystemClock
{
    int Today { get; }
}

public sealed class SystemClock : ISystemClock
{
    private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public int Today => (int)Math.Floor((DateTime.UtcNow - Epoch).TotalDays);
}