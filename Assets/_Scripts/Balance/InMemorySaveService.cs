public sealed class InMemorySaveService : ISaveService
{
    public SaveData Data { get; private set; } = new SaveData();

    public SaveLoadResult Load()
    {
        return SaveLoadResult.NewGame;
    }

    public void Save()
    {
    }

    public void Reset()
    {
        Data = new SaveData();
    }
}

public sealed class FixedSystemClock : ISystemClock
{
    public int Today { get; }

    public FixedSystemClock(int today)
    {
        Today = today;
    }
}