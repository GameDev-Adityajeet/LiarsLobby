using System.Collections.Generic;
using System.Text;

public static class BalanceReportFormatter
{
    public static string FormatRep(string title, IReadOnlyList<SimulationResult> results, double population)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine("=== " + title + " ===");

        foreach (SimulationResult result in results)
        {
            text.AppendLine(
                result.ProfileName
                + ": gates passed " + PercentFormat.Format(result.GatePassPercent)
                + " | vault cracked " + PercentFormat.Format(result.VaultPercent)
                + " | busted " + PercentFormat.Format(result.BustedPercent));
        }

        text.Append("Population mix: " + PercentFormat.Format(population) + " of gates passed");

        return text.ToString();
    }

    public static string FormatChecks(string title, IReadOnlyList<BalanceCheck> checks)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine("=== " + title + " ===");

        foreach (BalanceCheck check in checks)
        {
            text.AppendLine((check.Passed ? "PASS: " : "FAIL: ") + check.Label + " - " + check.Detail);
        }

        text.Append(BalanceEvaluator.AllPassed(checks)
            ? "BALANCE OK: every target is met."
            : "BALANCE NEEDS WORK: at least one target is missed.");

        return text.ToString();
    }
}