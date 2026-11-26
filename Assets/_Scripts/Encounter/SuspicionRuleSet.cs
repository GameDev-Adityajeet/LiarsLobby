using System;
using System.Collections.Generic;

public static class SuspicionRuleSet
{
    public static IReadOnlyList<ISuspicionRule> CreateDefault(GameBalanceSO balance)
    {
        if (balance == null)
        {
            throw new ArgumentNullException(nameof(balance));
        }

        return new List<ISuspicionRule>
        {
            new PlausibilityRule(balance.PlausibilityMultiplier),

            new ConditionalRule(
                SuspicionFactorType.WeaknessHit,
                -balance.WeaknessBonus,
                context => context.Guard.IsWeakTo(context.Input.Tactic, context.Input.Claim)),

            new ConditionalRule(
                SuspicionFactorType.ResistanceHit,
                balance.ResistancePenalty,
                context => context.Guard.Resists(context.Input.Tactic, context.Input.Claim)),

            new ConditionalRule(
                SuspicionFactorType.LedgerContradiction,
                balance.LedgerContradictionPenalty,
                context => context.ContradictsLedger),

            new ConditionalRule(
                SuspicionFactorType.MemoryContradiction,
                balance.MemoryContradictionPenalty,
                context => context.Result.ContradictsMemory),

            new ConditionalRule(
                SuspicionFactorType.ClaimReused,
                balance.ClaimReusePenalty,
                context => context.ClaimAlreadyUsed)
        };
    }
}