using System;

public static class ReplyMoodSelector
{
    public const int HighPlausibility = 7;
    public const int MediumPlausibility = 4;

    public static ReplyMood Select(JudgeInput input, int plausibility, bool contradictsMemory)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (contradictsMemory || ChangesRunStory(input))
        {
            return ReplyMood.Contradiction;
        }

        bool weak = input.Guard.IsWeakTo(input.Tactic, input.Claim);
        bool resisted = input.Guard.Resists(input.Tactic, input.Claim);

        if (weak && !resisted)
        {
            return ReplyMood.Hooked;
        }

        if (resisted && !weak)
        {
            return ReplyMood.Annoyed;
        }

        if (plausibility >= HighPlausibility)
        {
            return ReplyMood.High;
        }

        return plausibility >= MediumPlausibility ? ReplyMood.Medium : ReplyMood.Low;
    }

    private static bool ChangesRunStory(JudgeInput input)
    {
        string tag = input.Claim.LedgerTag;

        if (input.RunLedgerTags.Count == 0 || string.IsNullOrEmpty(tag))
        {
            return false;
        }

        foreach (string used in input.RunLedgerTags)
        {
            if (used == tag)
            {
                return false;
            }
        }

        return true;
    }
}