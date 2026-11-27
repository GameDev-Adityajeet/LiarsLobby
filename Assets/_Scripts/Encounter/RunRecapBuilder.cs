using System;
using System.Collections.Generic;

public sealed class RunRecapBuilder : IRunRecapBuilder
{
    private readonly IRunRewardCalculator _rewards;

    public RunRecapBuilder(IRunRewardCalculator rewards)
    {
        _rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
    }

    public RunRecap Build(RunSession run)
    {
        if (run == null)
        {
            throw new ArgumentNullException(nameof(run));
        }

        if (run.Status != RunStatus.Completed)
        {
            throw new InvalidOperationException("The run is not over yet.");
        }

        List<GateRecap> gates = new List<GateRecap>();
        List<string> memory = new List<string>();

        for (int i = 0; i < run.Guards.Count; i++)
        {
            GuardArchetypeSO guard = run.Guards[i];

            if (i >= run.FinishedGates.Count)
            {
                gates.Add(GateRecap.NotReached(guard.DisplayName, guard.Color));
                continue;
            }

            GateSession gate = run.FinishedGates[i];
            string memoryLine = GateMemoryDescriber.Describe(gate);

            GateRecapStatus status = gate.Evaluation.Outcome == GateOutcome.Passed
                ? GateRecapStatus.Passed
                : GateRecapStatus.Caught;

            gates.Add(new GateRecap(
                guard.DisplayName,
                guard.Color,
                status,
                GateReasonDescriber.Describe(gate),
                memoryLine));

            memory.Add(memoryLine);
        }

        string subtitle = run.VaultCracked
            ? "Every guard fooled. You take the loot."
            : run.PassedCount + "/" + run.GateCount + " guards fooled";

        return new RunRecap(
            ChooseTitle(run),
            subtitle,
            run.EndReason,
            run.VaultCracked,
            gates,
            memory,
            _rewards.Calculate(run));
    }

    private static string ChooseTitle(RunSession run)
    {
        if (run.VaultCracked)
        {
            return "VAULT CRACKED";
        }

        switch (run.EndReason)
        {
            case RunEndReason.OutOfStrikes:
                return "BUSTED";

            case RunEndReason.TimeUp:
                return "TIME'S UP";

            default:
                return "RUN COMPLETE";
        }
    }
}