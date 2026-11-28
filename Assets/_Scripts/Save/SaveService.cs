using System;

public enum SaveLoadResult
{
    NewGame,
    Loaded,
    RecoveredFromCorruption
}

public interface ISaveService
{
    SaveData Data { get; }
    SaveLoadResult Load();
    void Save();
    void Reset();
}

public sealed class SaveService : ISaveService
{
    private readonly ISaveStorage _storage;
    private readonly ISaveSerializer _serializer;
    private readonly string _key;

    public SaveData Data { get; private set; } = new SaveData();

    public SaveService(ISaveStorage storage, ISaveSerializer serializer, string key)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("A storage key is required.", nameof(key));
        }

        _key = key;
    }

    public SaveLoadResult Load()
    {
        if (!_storage.TryRead(_key, out string json) || string.IsNullOrWhiteSpace(json))
        {
            Data = new SaveData();
            return SaveLoadResult.NewGame;
        }

        if (_serializer.TryDeserialize(json, out SaveData loaded))
        {
            loaded.Sanitize();
            Data = loaded;
            return SaveLoadResult.Loaded;
        }

        _storage.Write(_key + SaveKeys.CorruptSuffix, json);
        Data = new SaveData();
        return SaveLoadResult.RecoveredFromCorruption;
    }

    public void Save()
    {
        Data.Sanitize();
        _storage.Write(_key, _serializer.Serialize(Data));
    }

    public void Reset()
    {
        Data = new SaveData();
        _storage.Delete(_key);
    }
}