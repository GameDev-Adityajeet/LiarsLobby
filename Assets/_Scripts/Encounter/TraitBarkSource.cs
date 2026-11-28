using System;
using System.Collections.Generic;

public sealed class TraitBarkSource : IBarkSource
{
    private readonly Dictionary<string, int> _next = new Dictionary<string, int>();

    public string NextBark(GuardArchetypeSO guard)
    {
        if (guard == null)
        {
            throw new ArgumentNullException(nameof(guard));
        }

        List<string> barks = new List<string>();

        foreach (TraitSO trait in guard.Traits)
        {
            if (trait == null)
            {
                continue;
            }

            foreach (string bark in trait.TellBarks)
            {
                if (!string.IsNullOrWhiteSpace(bark))
                {
                    barks.Add(bark.Trim());
                }
            }
        }

        if (barks.Count == 0)
        {
            return string.Empty;
        }

        string key = guard.Id ?? string.Empty;
        _next.TryGetValue(key, out int index);
        _next[key] = index + 1;

        return barks[index % barks.Count];
    }
}