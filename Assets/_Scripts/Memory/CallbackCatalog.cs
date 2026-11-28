using System;
using System.Collections.Generic;

public sealed class CallbackLines
{
    public string GuardId { get; }
    public string FooledLine { get; }
    public string CaughtLine { get; }

    public CallbackLines(string guardId, string fooledLine, string caughtLine)
    {
        if (string.IsNullOrWhiteSpace(guardId))
        {
            throw new ArgumentException("A guard id is required.", nameof(guardId));
        }

        GuardId = guardId;
        FooledLine = fooledLine ?? string.Empty;
        CaughtLine = caughtLine ?? string.Empty;
    }
}

public interface ICallbackSource
{
    bool TryGet(string guardId, out CallbackLines lines);
}

public sealed class CallbackCatalog : ICallbackSource
{
    private readonly Dictionary<string, CallbackLines> _lines = new Dictionary<string, CallbackLines>();

    public CallbackCatalog(IEnumerable<CallbackLines> lines)
    {
        if (lines == null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        foreach (CallbackLines entry in lines)
        {
            if (entry == null)
            {
                throw new ArgumentException("The callback list contains an empty entry.", nameof(lines));
            }

            if (_lines.ContainsKey(entry.GuardId))
            {
                throw new ArgumentException("Duplicate guard id '" + entry.GuardId + "'.", nameof(lines));
            }

            _lines.Add(entry.GuardId, entry);
        }
    }

    public bool TryGet(string guardId, out CallbackLines lines)
    {
        if (string.IsNullOrEmpty(guardId))
        {
            lines = null;
            return false;
        }

        return _lines.TryGetValue(guardId, out lines);
    }

    public static CallbackCatalog CreateDefault()
    {
        return new CallbackCatalog(new List<CallbackLines>
        {
            new CallbackLines("g_gus",
                "Weren't you the {claim}? Funny, I never got that invoice.",
                "You again. Still pretending to be the {claim}?"),

            new CallbackLines("g_marcus",
                "{Claim}, huh? Funny, nobody reported a thing. I'm watching you.",
                "I KNEW the {claim} story was a lie. Hands up."),

            new CallbackLines("g_dolores",
                "Oh no, you're the {claim} from before. Now I have to double-check things.",
                "Ugh, the {claim} again. I remember. I wrote it down."),

            new CallbackLines("g_vince",
                "The {claim}! Charming, but I have since had my doubts, darling.",
                "The {claim} from last time. Not fooled, still fabulous."),

            new CallbackLines("g_helga",
                "Records show a {claim} here before. This visit is under review.",
                "Previous attempt as {claim}: denied. Proceed with caution."),

            new CallbackLines("g_nina",
                "Ooh, you're that {claim}! I heard a rumor about you.",
                "I remember you, {claim}! Everyone's talking about it.")
        });
    }
}