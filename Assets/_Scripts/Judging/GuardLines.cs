using System;
using System.Collections.Generic;

public sealed class GuardLines
{
    private readonly Dictionary<ReplyMood, string[]> _pools = new Dictionary<ReplyMood, string[]>();

    public string GuardId { get; }

    public GuardLines(
        string guardId,
        string[] high,
        string[] medium,
        string[] low,
        string[] contradiction,
        string[] hooked,
        string[] annoyed)
    {
        if (string.IsNullOrWhiteSpace(guardId))
        {
            throw new ArgumentException("A guard id is required.", nameof(guardId));
        }

        GuardId = guardId;

        _pools[ReplyMood.High] = Clean(high);
        _pools[ReplyMood.Medium] = Clean(medium);
        _pools[ReplyMood.Low] = Clean(low);
        _pools[ReplyMood.Contradiction] = Clean(contradiction);
        _pools[ReplyMood.Hooked] = Clean(hooked);
        _pools[ReplyMood.Annoyed] = Clean(annoyed);
    }

    public IReadOnlyList<string> Get(ReplyMood mood)
    {
        return _pools.TryGetValue(mood, out string[] pool) ? pool : Array.Empty<string>();
    }

    private static string[] Clean(string[] lines)
    {
        List<string> clean = new List<string>();

        if (lines != null)
        {
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    clean.Add(line.Trim());
                }
            }
        }

        return clean.ToArray();
    }
}