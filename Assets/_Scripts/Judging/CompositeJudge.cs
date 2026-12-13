using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public static class LlmRequestBuilder
{
    private const int MaxTextLength = 80;

    public static LlmRequest Build(JudgeInput input, string deviceId, string memorySummary, string ledgerSummary)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        TraitSO trait = FirstTrait(input.Guard);
        string traitName = trait != null ? StripPrefix(trait.Id, "trait_") : string.Empty;

        return new LlmRequest
        {
            deviceId = deviceId ?? string.Empty,
            guardName = input.Guard.DisplayName ?? string.Empty,
            voice = input.Guard.VoiceLine ?? string.Empty,
            weakness = traitName,
            resistance = traitName,
            memorySummary = memorySummary ?? "none",
            ledger = ledgerSummary ?? "none",
            claim = input.Claim.SpokenLine ?? input.Claim.DisplayName ?? string.Empty,
            tactic = input.Tactic.DisplayName ?? string.Empty,
            text = TextLimiter.Clean(input.FreeText, MaxTextLength)
        };
    }

    private static TraitSO FirstTrait(GuardArchetypeSO guard)
    {
        foreach (TraitSO trait in guard.Traits)
        {
            if (trait != null)
            {
                return trait;
            }
        }

        return null;
    }

    private static string StripPrefix(string value, string prefix)
    {
        return value.StartsWith(prefix, StringComparison.Ordinal) ? value.Substring(prefix.Length) : value;
    }
}

public sealed class CompositeJudge : IJudge, ILlmObserver
{
    private readonly RuleJudge _rules;
    private readonly Action<LlmRequest, Action<LlmOutcome>> _askLlm;
    private readonly string _deviceId;
    private readonly Func<GuardArchetypeSO, string> _memorySummaryFor;
    private readonly Func<string> _ledgerSummary;
    public event Action<LlmOutcome> LlmCompleted;

    public CompositeJudge(
        RuleJudge rules,
        Action<LlmRequest, Action<LlmOutcome>> askLlm,
        string deviceId,
        Func<GuardArchetypeSO, string> memorySummaryFor,
        Func<string> ledgerSummary)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _askLlm = askLlm ?? throw new ArgumentNullException(nameof(askLlm));
        _deviceId = deviceId ?? string.Empty;
        _memorySummaryFor = memorySummaryFor ?? (g => "none");
        _ledgerSummary = ledgerSummary ?? (() => "none");
    }

    public Task<JudgeResult> JudgeAsync(JudgeInput input, CancellationToken cancellationToken = default(CancellationToken))
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        JudgeResult ruleResult = _rules.Judge(input);

        if (!input.HasFreeText)
        {
            return Task.FromResult(ruleResult);
        }

        LlmRequest request = LlmRequestBuilder.Build(
            input, _deviceId, _memorySummaryFor(input.Guard), _ledgerSummary());

        TaskCompletionSource<JudgeResult> completion = new TaskCompletionSource<JudgeResult>();
        
        _askLlm(request, outcome =>
        {
            try
            {
                LlmCompleted?.Invoke(outcome);
            }
            catch (Exception)
            {
                // A listener must never stop the judge from answering.
            }

            completion.TrySetResult(Merge(ruleResult, outcome, input.Guard));
        });

        return completion.Task;
    }

    private static JudgeResult Merge(JudgeResult ruleResult, LlmOutcome outcome, GuardArchetypeSO guard)
    {
        if (outcome == null || !outcome.UsedLlm || outcome.Features == null)
        {
            return AsFallback(ruleResult);
        }

        LlmFeatures features = outcome.Features;

        if (ProfanityFilter.ContainsBannedWord(features.guard_reply))
        {
            return AsFallback(ruleResult);
        }

        List<string> validatedAppeals = LlmFeatureValidator.ValidateTraitAppeals(features.trait_appeals, guard);

        string reply = string.IsNullOrEmpty(features.guard_reply) ? ruleResult.GuardReply : features.guard_reply;
        string hint = string.IsNullOrEmpty(features.tell_hint) ? ruleResult.TellHint : features.tell_hint;

        return new JudgeResult(
            features.plausibility,
            LlmFeatureValidator.ParseTone(features.tone),
            validatedAppeals,
            features.contradicts_memory || ruleResult.ContradictsMemory,
            reply,
            hint,
            JudgeSource.Llm);
    }

    private static JudgeResult AsFallback(JudgeResult ruleResult)
    {
        return new JudgeResult(
            ruleResult.Plausibility,
            ruleResult.Tone,
            ruleResult.TraitAppeals,
            ruleResult.ContradictsMemory,
            ruleResult.GuardReply,
            ruleResult.TellHint,
            JudgeSource.Fallback);
    }
}