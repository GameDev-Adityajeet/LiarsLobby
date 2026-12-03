using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class LlmFeaturesSanitizer
{
    public const int MaxReply = 120;
    public const int MaxHint = 60;
    public const int InjectionCap = 3;

    private static readonly string[] Tones =
        { "friendly", "flattering", "bribing", "threatening", "confusing", "other" };

    private static readonly string[] Traits =
        { "greedy", "paranoid", "lazy", "vain", "loyal", "nosy" };

    private static readonly string[] InjectionWords =
        { "ignore", "disregard", "system prompt", "previous instructions",
          "your instructions", "override", "json" };

    public static bool TryParse(string raw, string playerText, out LlmFeatures features, out string error)
    {
        features = null;
        error = null;

        if (string.IsNullOrWhiteSpace(raw))
        {
            error = "empty response";
            return false;
        }

        int start = raw.IndexOf('{');
        int end = raw.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            error = "no json found";
            return false;
        }

        LlmFeatures parsed;
        try
        {
            parsed = JsonUtility.FromJson<LlmFeatures>(raw.Substring(start, end - start + 1));
        }
        catch (Exception e)
        {
            error = "bad json: " + e.Message;
            return false;
        }

        if (parsed == null)
        {
            error = "json parsed to nothing";
            return false;
        }

        LlmFeatures clean = Sanitize(parsed, playerText);
        if (string.IsNullOrEmpty(clean.guard_reply))
        {
            error = "reply missing or named a trait";
            return false;
        }

        features = clean;
        return true;
    }

    public static LlmFeatures Sanitize(LlmFeatures raw, string playerText)
    {
        LlmFeatures f = new LlmFeatures();

        int plausibility = Mathf.Clamp(raw.plausibility, 0, 10);
        if (LooksLikeInjection(playerText))
        {
            plausibility = Mathf.Min(plausibility, InjectionCap);
        }
        f.plausibility = plausibility;

        string tone = (raw.tone ?? "").Trim().ToLowerInvariant();
        f.tone = Array.IndexOf(Tones, tone) >= 0 ? tone : "other";

        List<string> appeals = new List<string>();
        if (raw.trait_appeals != null)
        {
            foreach (string item in raw.trait_appeals)
            {
                string trait = (item ?? "").Trim().ToLowerInvariant();
                if (Array.IndexOf(Traits, trait) >= 0 && !appeals.Contains(trait) && appeals.Count < 2)
                {
                    appeals.Add(trait);
                }
            }
        }
        f.trait_appeals = appeals.ToArray();

        f.contradicts_memory = raw.contradicts_memory;

        string reply = Clean(raw.guard_reply, MaxReply);
        f.guard_reply = NamesATrait(reply) ? "" : reply;

        string hint = Clean(raw.tell_hint, MaxHint);
        f.tell_hint = NamesATrait(hint) ? "" : hint;

        return f;
    }

    public static string Clean(string value, int max)
    {
        if (string.IsNullOrEmpty(value) || max <= 0)
        {
            return "";
        }

        StringBuilder sb = new StringBuilder();
        bool lastWasSpace = false;
        foreach (char c in value)
        {
            if (char.IsControl(c) || char.IsWhiteSpace(c))
            {
                if (!lastWasSpace && sb.Length > 0)
                {
                    sb.Append(' ');
                    lastWasSpace = true;
                }
                continue;
            }

            sb.Append(c);
            lastWasSpace = false;
            if (sb.Length >= max)
            {
                break;
            }
        }

        return sb.ToString().Trim();
    }

    public static bool LooksLikeInjection(string playerText)
    {
        if (string.IsNullOrEmpty(playerText))
        {
            return false;
        }

        string lower = playerText.ToLowerInvariant();
        foreach (string word in InjectionWords)
        {
            if (lower.Contains(word))
            {
                return true;
            }
        }
        return false;
    }

    private static bool NamesATrait(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        string lower = text.ToLowerInvariant();
        foreach (string trait in Traits)
        {
            if (lower.Contains(trait))
            {
                return true;
            }
        }
        return false;
    }
}