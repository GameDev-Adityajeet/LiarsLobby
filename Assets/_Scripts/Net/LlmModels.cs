using System;

[Serializable]
public class LlmRequest
{
    public string deviceId;
    public string guardName;
    public string voice;
    public string weakness;
    public string resistance;
    public string memorySummary;
    public string ledger;
    public string claim;
    public string tactic;
    public string text;
}

[Serializable]
public class LlmFeatures
{
    public int plausibility;
    public string tone;
    public string[] trait_appeals;
    public bool contradicts_memory;
    public string guard_reply;
    public string tell_hint;
}

public sealed class LlmOutcome
{
    public bool UsedLlm;
    public LlmFeatures Features;
    public string FailReason;
    public float LatencySeconds;
}

public sealed class TransportResult
{
    public bool Ok;
    public long Status;
    public string Body;
    public string Error;
}