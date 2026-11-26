using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public sealed class RuleJudge : IJudge
{
    private readonly IGuardReplyProvider _replyProvider;

    public RuleJudge(IGuardReplyProvider replyProvider)
    {
        _replyProvider = replyProvider ?? throw new ArgumentNullException(nameof(replyProvider));
    }

    public Task<JudgeResult> JudgeAsync(JudgeInput input, CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<JudgeResult>(cancellationToken);
        }

        return Task.FromResult(Judge(input));
    }

    public JudgeResult Judge(JudgeInput input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        int plausibility = input.Claim.BasePlausibility + input.Tactic.PlausibilityModifier;
        plausibility = Math.Clamp(plausibility, JudgeResult.MinPlausibility, JudgeResult.MaxPlausibility);

        List<string> appeals = new List<string>();
        TraitSO firstTouchedTrait = CollectTraitAppeals(input, appeals);

        bool contradictsMemory = ContradictsMemory(input);
        string reply = _replyProvider.GetReply(input, plausibility, contradictsMemory);
        string tellHint = firstTouchedTrait != null ? firstTouchedTrait.TellDescription : string.Empty;

        return new JudgeResult(
            plausibility,
            input.Tactic.Tone,
            appeals,
            contradictsMemory,
            reply,
            tellHint,
            JudgeSource.Rule);
    }

    private static TraitSO CollectTraitAppeals(JudgeInput input, List<string> appeals)
    {
        TraitSO firstTouched = null;

        foreach (TraitSO trait in input.Guard.Traits)
        {
            if (trait == null)
            {
                continue;
            }

            bool touched = trait.IsWeakTo(input.Tactic, input.Claim) || trait.Resists(input.Tactic, input.Claim);

            if (!touched)
            {
                continue;
            }

            appeals.Add(trait.Id);

            if (firstTouched == null)
            {
                firstTouched = trait;
            }
        }

        return firstTouched;
    }

    private static bool ContradictsMemory(JudgeInput input)
    {
        if (input.RememberedLedgerTags.Count == 0)
        {
            return false;
        }

        foreach (string remembered in input.RememberedLedgerTags)
        {
            if (remembered == input.Claim.LedgerTag)
            {
                return false;
            }
        }

        return true;
    }
}