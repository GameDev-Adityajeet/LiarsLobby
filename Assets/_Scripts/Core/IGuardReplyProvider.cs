public interface IGuardReplyProvider
{
    string GetReply(JudgeInput input, int plausibility, bool contradictsMemory);
}