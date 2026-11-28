using System;
using System.Collections.Generic;

public sealed class PersonalityReplyProvider : IGuardReplyProvider
{
    private readonly IGuardDialogueSource _dialogue;
    private readonly IGuardReplyProvider _fallback;

    public PersonalityReplyProvider(IGuardDialogueSource dialogue, IGuardReplyProvider fallback)
    {
        _dialogue = dialogue ?? throw new ArgumentNullException(nameof(dialogue));
        _fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
    }

    public string GetReply(JudgeInput input, int plausibility, bool contradictsMemory)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (_dialogue.TryGet(input.Guard.Id, out GuardLines lines))
        {
            ReplyMood mood = ReplyMoodSelector.Select(input, plausibility, contradictsMemory);
            IReadOnlyList<string> pool = lines.Get(mood);

            if (pool.Count > 0)
            {
                string key = input.Guard.Id + "|" + input.Claim.Id + "|" + input.Tactic.Id + "|" + input.AttemptNumber;
                return pool[StableHash.Compute(key) % pool.Count];
            }
        }

        return _fallback.GetReply(input, plausibility, contradictsMemory);
    }
}