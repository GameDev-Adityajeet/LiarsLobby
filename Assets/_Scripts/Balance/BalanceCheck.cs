public sealed class BalanceCheck
{
    public string Label { get; }
    public bool Passed { get; }
    public string Detail { get; }

    public BalanceCheck(string label, bool passed, string detail)
    {
        Label = label ?? string.Empty;
        Passed = passed;
        Detail = detail ?? string.Empty;
    }
}