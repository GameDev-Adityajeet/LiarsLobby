using System;
using System.Collections.Generic;

public sealed class JudgeResult
{
    public const int MinPlausibility = 0;
    public const int MaxPlausibility = 10;
    public const int MaxGuardReplyLength = 120;
    public const int MaxTellHintLength = 60;

    public int Plausibility { get; }
    public ToneType Tone { get; }
    public IReadOnlyList<string> TraitAppeals { get; }
    public bool ContradictsMemory { get; }
    public string GuardReply { get; }
    public string TellHint { get; }
    public JudgeSource Source { get; }

    public JudgeResult(
        int plausibility,
        ToneType tone,
        IReadOnlyList<string> traitAppeals,
        bool contradictsMemory,
        string guardReply,
        string tellHint,
        JudgeSource source)
    {
        Plausibility = Math.Clamp(plausibility, MinPlausibility, MaxPlausibility);
        Tone = tone;
        TraitAppeals = new List<string>(traitAppeals ?? Array.Empty<string>());
        ContradictsMemory = contradictsMemory;
        GuardReply = TextLimiter.Clean(guardReply, MaxGuardReplyLength);
        TellHint = TextLimiter.Clean(tellHint, MaxTellHintLength);
        Source = source;
    }
}