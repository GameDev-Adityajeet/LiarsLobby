using System;
using System.Collections.Generic;

public sealed class BalanceEvaluator
{
    private readonly BalanceTargets _targets;

    public BalanceEvaluator(BalanceTargets targets)
    {
        _targets = targets ?? throw new ArgumentNullException(nameof(targets));
    }

    public static bool AllPassed(IReadOnlyList<BalanceCheck> checks)
    {
        foreach (BalanceCheck check in checks)
        {
            if (!check.Passed)
            {
                return false;
            }
        }

        return true;
    }

    public double PopulationPassPercent(IReadOnlyList<SimulationResult> results, IReadOnlyList<PlayerProfile> profiles)
    {
        double weighted = 0.0;
        double totalWeight = 0.0;

        foreach (PlayerProfile profile in profiles)
        {
            SimulationResult result = Find(results, profile.Role);

            if (result == null)
            {
                continue;
            }

            weighted += profile.Weight * result.GatePassPercent;
            totalWeight += profile.Weight;
        }

        return totalWeight > 0.0 ? weighted / totalWeight : 0.0;
    }

    public IReadOnlyList<BalanceCheck> Evaluate(IReadOnlyList<SimulationResult> results, IReadOnlyList<PlayerProfile> profiles)
    {
        List<BalanceCheck> checks = new List<BalanceCheck>();

        SimulationResult oneTrick = Find(results, PlayerRole.OneTrick);
        SimulationResult storyteller = Find(results, PlayerRole.Storyteller);
        SimulationResult expert = Find(results, PlayerRole.Expert);

        double population = PopulationPassPercent(results, profiles);
        bool hasAny = results.Count > 0;

        checks.Add(new BalanceCheck(
            "The population passes a healthy share of gates",
            hasAny && population >= _targets.PopulationMin && population <= _targets.PopulationMax,
            PercentFormat.Format(population) + " (target " + PercentFormat.Format(_targets.PopulationMin)
                + " to " + PercentFormat.Format(_targets.PopulationMax) + ")"));

        checks.Add(oneTrick == null
            ? Missing("Spamming one move is not a free win")
            : new BalanceCheck(
                "Spamming one move is not a free win",
                oneTrick.GatePassPercent <= _targets.OneTrickMax,
                PercentFormat.Format(oneTrick.GatePassPercent) + " (target at most " + PercentFormat.Format(_targets.OneTrickMax) + ")"));

        checks.Add(expert == null
            ? Missing("Skill is rewarded")
            : new BalanceCheck(
                "Skill is rewarded",
                expert.GatePassPercent >= _targets.ExpertMin,
                PercentFormat.Format(expert.GatePassPercent) + " (target at least " + PercentFormat.Format(_targets.ExpertMin) + ")"));

        if (expert == null || storyteller == null)
        {
            checks.Add(Missing("Reading the guards beats guessing"));
        }
        else
        {
            double gap = expert.GatePassPercent - storyteller.GatePassPercent;

            checks.Add(new BalanceCheck(
                "Reading the guards beats guessing",
                gap >= _targets.SkillGapMin,
                "gap " + gap.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)
                    + " points (target at least " + _targets.SkillGapMin.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ")"));
        }

        return checks;
    }

    private static BalanceCheck Missing(string label)
    {
        return new BalanceCheck(label, false, "no results for that player type");
    }

    private static SimulationResult Find(IReadOnlyList<SimulationResult> results, PlayerRole role)
    {
        foreach (SimulationResult result in results)
        {
            if (result.Role == role)
            {
                return result;
            }
        }

        return null;
    }
}