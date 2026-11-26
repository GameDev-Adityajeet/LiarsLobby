public readonly struct ChipOption
{
    public string Id { get; }
    public string Label { get; }
    public bool IsLocked { get; }
    public string LockedHint { get; }

    public ChipOption(string id, string label, bool isLocked, string lockedHint = "")
    {
        Id = id;
        Label = label;
        IsLocked = isLocked;
        LockedHint = lockedHint ?? string.Empty;
    }
}