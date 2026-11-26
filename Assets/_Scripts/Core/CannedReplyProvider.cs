public sealed class CannedReplyProvider : IGuardReplyProvider
{
    private const int HighPlausibility = 7;
    private const int MediumPlausibility = 4;

    private static readonly string[] HighLines =
    {
        "Hmm. That actually sounds reasonable.",
        "Right, right. That tracks.",
        "Huh. Okay, I can buy that."
    };

    private static readonly string[] MediumLines =
    {
        "I'm not so sure about that...",
        "Hmm. Say that again?",
        "That's... possible, I suppose."
    };

    private static readonly string[] LowLines =
    {
        "That doesn't add up.",
        "Really? You expect me to believe that?",
        "Come on. Try harder."
    };

    private static readonly string[] ContradictionLines =
    {
        "Wait. That's not what you told me before.",
        "Funny. Last time you were someone else entirely.",
        "Your story keeps changing, friend."
    };

    public string GetReply(JudgeInput input, int plausibility, bool contradictsMemory)
    {
        string[] pool = ChoosePool(plausibility, contradictsMemory);

        string key = input.Guard.Id + "|" + input.Claim.Id + "|" + input.Tactic.Id + "|" + input.AttemptNumber;
        int index = StableHash.Compute(key) % pool.Length;

        return pool[index];
    }

    private static string[] ChoosePool(int plausibility, bool contradictsMemory)
    {
        if (contradictsMemory)
        {
            return ContradictionLines;
        }

        if (plausibility >= HighPlausibility)
        {
            return HighLines;
        }

        if (plausibility >= MediumPlausibility)
        {
            return MediumLines;
        }

        return LowLines;
    }
}