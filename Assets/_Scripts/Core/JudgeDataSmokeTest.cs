using UnityEngine;

public class JudgeDataSmokeTest : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;

    [ContextMenu("Run Smoke Test")]
    private void RunSmokeTest()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO marcus = library.Guards.Get("g_marcus");
        ClaimSO plumber = library.Claims.Get("claim_plumber");
        ClaimSO inspector = library.Claims.Get("claim_inspector");
        TacticSO bribe = library.Tactics.Get("tactic_bribe");
        TacticSO flatter = library.Tactics.Get("tactic_flatter");

        // Content from Steps 4 to 6
        Check("Gus is weak to Bribe", gus.IsWeakTo(bribe, plumber));
        Check("Gus resists the Inspector claim", gus.Resists(flatter, inspector));
        Check("Marcus is weak to the Plumber claim", marcus.IsWeakTo(flatter, plumber));
        Check("Gus is NOT weak to Flatter + Plumber", !gus.IsWeakTo(flatter, plumber));

        // JudgeInput
        JudgeInput longInput = new JudgeInput(gus, plumber, bribe, "   " + new string('a', 200) + "   ", 1, null, null);
        Check("Free text is cut to 80 characters", longInput.FreeText.Length == 80);
        Check("Long input counts as having free text", longInput.HasFreeText);

        JudgeInput chipsOnly = new JudgeInput(gus, plumber, bribe, null, 0, null, null);
        Check("Null text becomes empty (chips only)", !chipsOnly.HasFreeText);
        Check("Attempt number 0 is raised to 1", chipsOnly.AttemptNumber == 1);
        Check("Null ledger lists become empty lists", chipsOnly.RememberedLedgerTags.Count == 0 && chipsOnly.RunLedgerTags.Count == 0);

        // JudgeResult
        JudgeResult high = new JudgeResult(99, ToneType.Bribing, new[] { "trait_greedy" }, false, new string('x', 300), new string('y', 100), JudgeSource.Rule);
        Check("Plausibility 99 is clamped to 10", high.Plausibility == 10);
        Check("Guard reply is cut to 120 characters", high.GuardReply.Length == 120);
        Check("Tell hint is cut to 60 characters", high.TellHint.Length == 60);
        Check("Trait appeals were kept", high.TraitAppeals.Count == 1 && high.TraitAppeals[0] == "trait_greedy");

        JudgeResult low = new JudgeResult(-5, ToneType.Other, null, true, null, null, JudgeSource.Fallback);
        Check("Plausibility -5 is clamped to 0", low.Plausibility == 0);
        Check("Null reply becomes empty text", low.GuardReply == string.Empty);
        Check("Null trait appeals become an empty list", low.TraitAppeals.Count == 0);

        Debug.Log("Smoke test finished. If you see no red FAIL lines, everything works.");
    }

    private static void Check(string label, bool passed)
    {
        if (passed)
        {
            Debug.Log("PASS: " + label);
        }
        else
        {
            Debug.LogError("FAIL: " + label);
        }
    }
}