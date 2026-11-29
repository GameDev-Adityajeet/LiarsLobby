using System;

public sealed class BalanceTargets
{
    public double PopulationMin { get; }
    public double PopulationMax { get; }
    public double OneTrickMax { get; }
    public double ExpertMin { get; }
    public double SkillGapMin { get; }

    public static BalanceTargets Default => new BalanceTargets(55.0, 70.0, 55.0, 75.0, 20.0);

    public static BalanceTargets MemorySteadyState => new BalanceTargets(40.0, 55.0, 40.0, 70.0, 20.0);

    public BalanceTargets(double populationMin, double populationMax, double oneTrickMax, double expertMin, double skillGapMin)
    {
        if (populationMin > populationMax)
        {
            throw new ArgumentOutOfRangeException(nameof(populationMin), "The minimum cannot be above the maximum.");
        }

        PopulationMin = populationMin;
        PopulationMax = populationMax;
        OneTrickMax = oneTrickMax;
        ExpertMin = expertMin;
        SkillGapMin = skillGapMin;
    }
}