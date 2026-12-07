using System;
using System.Collections.Generic;

public static class ProfanityFilter
{
    private static readonly string[] Banned = { "fuck", "shit", "bitch", "cunt", "nigger", "faggot" };

    public static bool ContainsBannedWord(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        string lower = text.ToLowerInvariant();

        foreach (string word in Banned)
        {
            if (lower.Contains(word))
            {
                return true;
            }
        }

        return false;
    }
}

public static class LlmFeatureValidator
{
    public static ToneType ParseTone(string tone)
    {
        if (string.IsNullOrWhiteSpace(tone))
        {
            return ToneType.Other;
        }

        switch (tone.Trim().ToLowerInvariant())
        {
            case "friendly": return ToneType.Friendly;
            case "flattering": return ToneType.Flattering;
            case "bribing": return ToneType.Bribing;
            case "threatening": return ToneType.Threatening;
            case "confusing": return ToneType.Confusing;
            default: return ToneType.Other;
        }
    }

    public static List<string> ValidateTraitAppeals(string[] claimed, GuardArchetypeSO guard)
    {
        List<string> result = new List<string>();

        if (claimed == null || guard == null)
        {
            return result;
        }

        foreach (TraitSO trait in guard.Traits)
        {
            if (trait == null || string.IsNullOrEmpty(trait.Id))
            {
                continue;
            }

            string bareName = StripPrefix(trait.Id, "trait_");

            foreach (string claim in claimed)
            {
                string bareClaim = (claim ?? string.Empty).Trim().ToLowerInvariant();

                if (bareClaim == bareName && !result.Contains(trait.Id))
                {
                    result.Add(trait.Id);
                }
            }
        }

        return result;
    }

    private static string StripPrefix(string value, string prefix)
    {
        return value.StartsWith(prefix, StringComparison.Ordinal) ? value.Substring(prefix.Length) : value;
    }
}