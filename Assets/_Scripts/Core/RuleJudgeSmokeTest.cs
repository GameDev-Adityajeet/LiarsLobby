using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class RuleJudgeSmokeTest : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;

    [ContextMenu("Run Smoke Test")]
    private void RunSmokeTest()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        ClaimSO plumber = library.Claims.Get("claim_plumber");
        ClaimSO inspector = library.Claims.Get("claim_inspector");
        ClaimSO cousin = library.Claims.Get("claim_cousin");
        TacticSO friendly = library.Tactics.Get("tactic_friendly");
        TacticSO flatter = library.Tactics.Get("tactic_flatter");
        TacticSO bribe = library.Tactics.Get("tactic_bribe");
        TacticSO confuse = library.Tactics.Get("tactic_confuse");

        RuleJudge ruleJudge = new RuleJudge(new CannedReplyProvider());
        IJudge judge = ruleJudge;

        // Neutral move: plumber + friendly against greedy Gus
        JudgeInput neutralInput = new JudgeInput(gus, plumber, friendly, null, 1, null, null);
        JudgeResult neutral = ruleJudge.Judge(neutralInput);

        Check("Plausibility = claim base + tactic modifier",
            neutral.Plausibility == plumber.BasePlausibility + friendly.PlausibilityModifier);
        Check("Tone is copied from the tactic", neutral.Tone == ToneType.Friendly);
        Check("Source is Rule", neutral.Source == JudgeSource.Rule);
        Check("A neutral move touches no traits", neutral.TraitAppeals.Count == 0);
        Check("A neutral move gives no tell hint", neutral.TellHint == string.Empty);

        // Weakness hit: bribe against greedy Gus
        JudgeResult weakHit = ruleJudge.Judge(new JudgeInput(gus, plumber, bribe, null, 1, null, null));
        Check("Bribing Gus appeals to his trait",
            weakHit.TraitAppeals.Count == 1 && weakHit.TraitAppeals[0] == gus.Traits[0].Id);
        Check("The tell hint is the trait's behavior description",
            weakHit.TellHint == TextLimiter.Clean(gus.Traits[0].TellDescription, JudgeResult.MaxTellHintLength));

        // Resistance hit: inspector claim against greedy Gus
        JudgeResult resistHit = ruleJudge.Judge(new JudgeInput(gus, inspector, flatter, null, 1, null, null));
        Check("A resisted claim also counts as touching the trait", resistHit.TraitAppeals.Count == 1);

        // Plausibility is clamped to 0..10
        JudgeResult lowest = ruleJudge.Judge(new JudgeInput(gus, cousin, confuse, null, 1, null, null));
        int expectedLowest = Mathf.Clamp(cousin.BasePlausibility + confuse.PlausibilityModifier, 0, 10);
        Check("Plausibility never goes below 0", lowest.Plausibility == expectedLowest && lowest.Plausibility >= 0);

        // Memory contradiction
        string[] remembered = { "contractor" };
        JudgeResult contradiction = ruleJudge.Judge(new JudgeInput(gus, inspector, friendly, null, 1, remembered, null));
        JudgeResult consistent = ruleJudge.Judge(new JudgeInput(gus, plumber, friendly, null, 1, remembered, null));
        JudgeResult noMemory = ruleJudge.Judge(new JudgeInput(gus, inspector, friendly, null, 1, null, null));
        Check("A different identity contradicts memory", contradiction.ContradictsMemory);
        Check("The same identity tag does not contradict memory", !consistent.ContradictsMemory);
        Check("No memory means no contradiction", !noMemory.ContradictsMemory);

        // Replies
        Check("The guard always has a reply", neutral.GuardReply.Length > 0);
        Check("The reply fits the 120 character limit", neutral.GuardReply.Length <= JudgeResult.MaxGuardReplyLength);
        JudgeResult neutralAgain = ruleJudge.Judge(neutralInput);
        Check("The same input always gives the same reply", neutral.GuardReply == neutralAgain.GuardReply);

        // IJudge behavior
        Task<JudgeResult> task = judge.JudgeAsync(neutralInput);
        Check("JudgeAsync completes instantly with the same result",
            task.IsCompleted && task.Result.Plausibility == neutral.Plausibility);

        CancellationTokenSource cancelSource = new CancellationTokenSource();
        cancelSource.Cancel();
        Task<JudgeResult> cancelled = judge.JudgeAsync(neutralInput, cancelSource.Token);
        Check("A cancelled request is reported as cancelled", cancelled.IsCanceled);

        Debug.Log("Rule judge smoke test finished. If you see no red FAIL lines, everything works.");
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