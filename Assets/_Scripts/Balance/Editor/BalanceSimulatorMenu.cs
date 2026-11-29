using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class BalanceSimulatorMenu
{
    private const int RunsPerSetting = 1000;
    private const int Seed = 12345;
    private const int GatesPerRun = 4;

    private static readonly int[] RepLevels = { 0, 60, 999 };

    [MenuItem("Liars Lobby/Run Balance Simulation")]
    public static void Run()
    {
        ContentLibrarySO library = FindAsset<ContentLibrarySO>();
        GameBalanceSO balance = FindAsset<GameBalanceSO>();

        if (library == null || balance == null)
        {
            Debug.LogError("Could not find the ContentLibrary or GameBalance asset in the project.");
            return;
        }

        try
        {
            Simulate(library, balance);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static void Simulate(ContentLibrarySO library, GameBalanceSO balance)
    {
        GateRules rules = GateRules.FromBalance(balance);

        BalanceSimulator simulator = new BalanceSimulator(
            library.Guards,
            library.Claims,
            library.Tactics,
            new RuleJudge(new CannedReplyProvider()),
            new SuspicionCalculator(SuspicionRuleSet.CreateDefault(balance)),
            rules,
            new GateOutcomeEvaluator(rules),
            GatesPerRun,
            balance.MaxStrikes);

        IReadOnlyList<PlayerProfile> profiles = PlayerProfiles.CreateDefault();

        bool[] modes = { false, true };
        double startTime = EditorApplication.timeSinceStartup;
        int totalSteps = modes.Length * RepLevels.Length * profiles.Count;
        int step = 0;
        bool everythingOk = true;

        foreach (bool withMemory in modes)
        {
            BalanceEvaluator evaluator = new BalanceEvaluator(
                withMemory ? BalanceTargets.MemorySteadyState : BalanceTargets.Default);

            string mode = withMemory ? "heavy play, guards remember you" : "first runs, no memory";
            IReadOnlyList<BalanceCheck> checks = null;

            foreach (int rep in RepLevels)
            {
                List<SimulationResult> results = new List<SimulationResult>();

                foreach (PlayerProfile profile in profiles)
                {
                    EditorUtility.DisplayProgressBar(
                        "Balance simulation",
                        "Rep " + rep + " (" + mode + "): " + profile.Name,
                        (float)step / totalSteps);

                    results.Add(simulator.Simulate(profile, rep, RunsPerSetting, Seed, withMemory));
                    step++;
                }

                double population = evaluator.PopulationPassPercent(results, profiles);
                Debug.Log(BalanceReportFormatter.FormatRep("Rep " + rep + " (" + mode + ")", results, population));

                if (checks == null)
                {
                    checks = evaluator.Evaluate(results, profiles);
                }
            }

            string verdict = BalanceReportFormatter.FormatChecks(
                "Balance checks at Rep " + RepLevels[0] + " (" + mode + ")", checks);

            bool ok = BalanceEvaluator.AllPassed(checks);
            everythingOk &= ok;

            if (ok)
            {
                Debug.Log(verdict);
            }
            else
            {
                Debug.LogWarning(verdict);
            }
        }

        string seconds = (EditorApplication.timeSinceStartup - startTime).ToString("0.0");

        Debug.Log("Balance simulation finished in " + seconds + " seconds (" + RunsPerSetting + " runs per setting). "
            + (everythingOk ? "ALL TARGETS MET." : "SOME TARGETS MISSED."));
    }

    private static T FindAsset<T>() where T : Object
    {
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);

        if (guids.Length == 0)
        {
            return null;
        }

        return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }
}