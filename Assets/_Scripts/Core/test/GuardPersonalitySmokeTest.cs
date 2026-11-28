using System;
using System.Collections.Generic;
using UnityEngine;

public class GuardPersonalitySmokeTest : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;

    private int _passed;
    private int _failed;

    [ContextMenu("Run Smoke Test")]
    private void RunSmokeTest()
    {
        _passed = 0;
        _failed = 0;

        TestCatalog();
        TestMoodSelector();
        TestReplyProvider();
        TestBarkSource();
        TestBarkTimer();

        Debug.Log("Guard personality smoke test finished: " + _passed + " passed, " + _failed + " failed.");
    }

    private void TestCatalog()
    {
        GuardDialogueCatalog catalog = GuardDialogueCatalog.CreateDefault();

        bool everyGuardHasLines = true;

        foreach (GuardArchetypeSO guard in library.Guards.All)
        {
            if (!catalog.TryGet(guard.Id, out GuardLines lines))
            {
                Debug.LogError("No personality lines for guard id '" + guard.Id + "'.");
                everyGuardHasLines = false;
            }
        }

        Check("Every guard in the library has personality lines", everyGuardHasLines);

        bool everyPoolFilled = true;
        bool everyLineShort = true;
        HashSet<string> seen = new HashSet<string>();
        bool allUnique = true;

        foreach (GuardArchetypeSO guard in library.Guards.All)
        {
            catalog.TryGet(guard.Id, out GuardLines lines);

            foreach (ReplyMood mood in Enum.GetValues(typeof(ReplyMood)))
            {
                IReadOnlyList<string> pool = lines.Get(mood);

                if (pool.Count < 2)
                {
                    everyPoolFilled = false;
                }

                foreach (string line in pool)
                {
                    if (line.Length > JudgeResult.MaxGuardReplyLength)
                    {
                        everyLineShort = false;
                    }

                    if (!seen.Add(line))
                    {
                        allUnique = false;
                    }
                }
            }
        }

        Check("Every guard has at least two lines for every mood", everyPoolFilled);
        Check("Every line fits the reply length limit", everyLineShort);
        Check("No two guards share a line, so each has a distinct voice", allUnique);

        Check("An unknown or empty guard id has no lines",
            !catalog.TryGet("g_nobody", out GuardLines none) && none == null && !catalog.TryGet(string.Empty, out none));

        Check("A duplicate guard id is rejected", Throws<ArgumentException>(() =>
            new GuardDialogueCatalog(new List<GuardLines> { Lines("g_a"), Lines("g_a") })));
        Check("An empty dialogue entry is rejected", Throws<ArgumentException>(() =>
            new GuardDialogueCatalog(new List<GuardLines> { null })));
        Check("A null dialogue list is rejected", Throws<ArgumentNullException>(() => new GuardDialogueCatalog(null)));
        Check("Lines need a guard id", Throws<ArgumentException>(() => Lines(" ")));

        GuardLines blank = new GuardLines("g_x", new[] { "  ", null, " hi " }, null, null, null, null, null);
        Check("Blank lines are dropped and the rest are trimmed",
            blank.Get(ReplyMood.High).Count == 1 && blank.Get(ReplyMood.High)[0] == "hi" && blank.Get(ReplyMood.Low).Count == 0);
    }

    private void TestMoodSelector()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO marcus = library.Guards.Get("g_marcus");

        ClaimSO plumber = library.Claims.Get("claim_plumber");
        ClaimSO delivery = library.Claims.Get("claim_delivery");
        ClaimSO newHire = library.Claims.Get("claim_newhire");
        ClaimSO inspector = library.Claims.Get("claim_inspector");
        ClaimSO cousin = library.Claims.Get("claim_cousin");

        TacticSO friendly = library.Tactics.Get("tactic_friendly");
        TacticSO flatter = library.Tactics.Get("tactic_flatter");
        TacticSO bribe = library.Tactics.Get("tactic_bribe");
        TacticSO threaten = library.Tactics.Get("tactic_threaten");
        TacticSO confuse = library.Tactics.Get("tactic_confuse");

        Check("Hitting a weakness makes the guard hooked",
            ReplyMoodSelector.Select(Input(gus, plumber, bribe, null), 5, false) == ReplyMood.Hooked);

        Check("Hitting a resistance makes the guard annoyed",
            ReplyMoodSelector.Select(Input(gus, inspector, friendly, null), 7, false) == ReplyMood.Annoyed);

        Check("A weakness and a resistance together fall back to plausibility",
            ReplyMoodSelector.Select(Input(marcus, plumber, threaten, null), 4, false) == ReplyMood.Medium);

        Check("A believable neutral move gets a high mood",
            ReplyMoodSelector.Select(Input(gus, plumber, friendly, null), 7, false) == ReplyMood.High);

        Check("A so-so neutral move gets a medium mood",
            ReplyMoodSelector.Select(Input(gus, newHire, flatter, null), 5, false) == ReplyMood.Medium);

        Check("A hopeless neutral move gets a low mood",
            ReplyMoodSelector.Select(Input(gus, cousin, confuse, null), 0, false) == ReplyMood.Low);

        Check("A memory contradiction always wins",
            ReplyMoodSelector.Select(Input(gus, plumber, bribe, null), 5, true) == ReplyMood.Contradiction);

        string[] ledgerTags = { "contractor" };

        Check("A claim with a new identity tag changes the story",
            ReplyMoodSelector.Select(Input(gus, inspector, friendly, ledgerTags), 7, false) == ReplyMood.Contradiction);

        Check("A claim with a tag already used this run keeps the story",
            ReplyMoodSelector.Select(Input(gus, delivery, friendly, ledgerTags), 7, false) == ReplyMood.High);

        Check("An empty run ledger never changes the story",
            ReplyMoodSelector.Select(Input(gus, inspector, friendly, new string[0]), 7, false) != ReplyMood.Contradiction);

        Check("A null input is rejected",
            Throws<ArgumentNullException>(() => ReplyMoodSelector.Select(null, 5, false)));
    }

    private void TestReplyProvider()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO marcus = library.Guards.Get("g_marcus");
        ClaimSO plumber = library.Claims.Get("claim_plumber");
        TacticSO bribe = library.Tactics.Get("tactic_bribe");
        TacticSO friendly = library.Tactics.Get("tactic_friendly");

        GuardDialogueCatalog catalog = GuardDialogueCatalog.CreateDefault();
        CannedReplyProvider canned = new CannedReplyProvider();
        PersonalityReplyProvider provider = new PersonalityReplyProvider(catalog, canned);

        JudgeInput bribeGus = Input(gus, plumber, bribe, null);
        string reply = provider.GetReply(bribeGus, 5, false);

        catalog.TryGet("g_gus", out GuardLines gusLines);
        Check("A bribed greedy guard answers from his hooked lines",
            Contains(gusLines.Get(ReplyMood.Hooked), reply));

        Check("The same input always gives the same reply", reply == provider.GetReply(bribeGus, 5, false));

        catalog.TryGet("g_marcus", out GuardLines marcusLines);
        string marcusReply = provider.GetReply(Input(marcus, plumber, friendly, null), 7, false);
        Check("A paranoid guard answers from his own hooked lines",
            Contains(marcusLines.Get(ReplyMood.Hooked), marcusReply) && !Contains(gusLines.Get(ReplyMood.Hooked), marcusReply));

        Check("Every reply fits the length limit", reply.Length > 0 && reply.Length <= JudgeResult.MaxGuardReplyLength
            && marcusReply.Length <= JudgeResult.MaxGuardReplyLength);

        GuardArchetypeSO stranger = ScriptableObject.CreateInstance<GuardArchetypeSO>();
        JudgeInput strangerInput = Input(stranger, plumber, friendly, null);
        string strangerReply = provider.GetReply(strangerInput, 7, false);
        Check("A guard without personality lines gets the fallback reply",
            strangerReply == canned.GetReply(strangerInput, 7, false) && strangerReply.Length > 0);
        DestroyImmediate(stranger);

        PersonalityReplyProvider emptyPools = new PersonalityReplyProvider(
            new GuardDialogueCatalog(new List<GuardLines> { new GuardLines("g_gus", null, null, null, null, null, null) }), canned);
        Check("A guard whose pools are empty also gets the fallback reply",
            emptyPools.GetReply(bribeGus, 5, false) == canned.GetReply(bribeGus, 5, false));

        string neutralAttempt1 = provider.GetReply(Input(gus, plumber, friendly, null, 1), 7, false);
        Check("A reply is stable for each attempt number",
            neutralAttempt1 == provider.GetReply(Input(gus, plumber, friendly, null, 1), 7, false));

        Check("A null input is rejected", Throws<ArgumentNullException>(() => provider.GetReply(null, 5, false)));
        Check("The provider needs a dialogue source", Throws<ArgumentNullException>(
            () => new PersonalityReplyProvider(null, canned)));
        Check("The provider needs a fallback", Throws<ArgumentNullException>(
            () => new PersonalityReplyProvider(catalog, null)));

        RuleJudge judge = new RuleJudge(provider);
        JudgeResult result = judge.Judge(bribeGus);
        Check("The rule judge speaks with the guard's personality",
            Contains(gusLines.Get(ReplyMood.Hooked), result.GuardReply));
    }

    private void TestBarkSource()
    {
        GuardArchetypeSO gus = library.Guards.Get("g_gus");
        GuardArchetypeSO marcus = library.Guards.Get("g_marcus");

        List<string> gusBarks = new List<string>();

        foreach (TraitSO trait in gus.Traits)
        {
            foreach (string bark in trait.TellBarks)
            {
                gusBarks.Add(bark.Trim());
            }
        }

        Check("The greedy guard has at least two barks to cycle through", gusBarks.Count >= 2);

        TraitBarkSource source = new TraitBarkSource();
        string first = source.NextBark(gus);
        string second = source.NextBark(gus);

        Check("Barks come from the guard's own trait", first == gusBarks[0] && second == gusBarks[1]);

        for (int i = 2; i < gusBarks.Count; i++)
        {
            source.NextBark(gus);
        }

        Check("The barks cycle back to the start", source.NextBark(gus) == gusBarks[0]);

        Check("Two guards cycle independently",
            source.NextBark(marcus) != string.Empty && source.NextBark(gus) == gusBarks[1 % gusBarks.Count]);

        GuardArchetypeSO silent = ScriptableObject.CreateInstance<GuardArchetypeSO>();
        Check("A guard with no traits has no barks", new TraitBarkSource().NextBark(silent) == string.Empty);
        DestroyImmediate(silent);

        Check("A null guard is rejected", Throws<ArgumentNullException>(() => source.NextBark(null)));
    }

    private void TestBarkTimer()
    {
        IdleBarkTimer timer = new IdleBarkTimer(9f);

        Check("A new timer is empty", timer.Elapsed == 0f && Math.Abs(timer.Interval - 9f) < 0.001f);

        Check("The timer stays quiet before the interval", !timer.Tick(4f) && !timer.Tick(4f));
        Check("The timer fires once the interval is reached", timer.Tick(1.5f));
        Check("The timer starts again after firing", timer.Elapsed == 0f && !timer.Tick(1f));

        float before = timer.Elapsed;
        bool ignored = !timer.Tick(0f) && !timer.Tick(-3f) && !timer.Tick(float.NaN) && !timer.Tick(float.PositiveInfinity);
        Check("Zero, negative and invalid ticks are ignored", ignored && timer.Elapsed == before);

        timer.Tick(8f);
        timer.Reset();
        Check("Reset empties the timer", timer.Elapsed == 0f && !timer.Tick(8f));

        IdleBarkTimer big = new IdleBarkTimer(2f);
        Check("One huge tick fires only once", big.Tick(100f) && big.Elapsed == 0f);

        Check("An interval must be above zero",
            Throws<ArgumentOutOfRangeException>(() => new IdleBarkTimer(0f))
            && Throws<ArgumentOutOfRangeException>(() => new IdleBarkTimer(-1f))
            && Throws<ArgumentOutOfRangeException>(() => new IdleBarkTimer(float.NaN)));
    }

    private static GuardLines Lines(string id)
    {
        return new GuardLines(id, new[] { "a" }, new[] { "b" }, new[] { "c" }, new[] { "d" }, new[] { "e" }, new[] { "f" });
    }

    private static JudgeInput Input(GuardArchetypeSO guard, ClaimSO claim, TacticSO tactic, string[] runTags, int attempt = 1)
    {
        return new JudgeInput(guard, claim, tactic, string.Empty, attempt, null, runTags);
    }

    private static bool Contains(IReadOnlyList<string> pool, string line)
    {
        foreach (string entry in pool)
        {
            if (entry == line)
            {
                return true;
            }
        }

        return false;
    }

    private bool Throws<T>(Action action) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            return true;
        }

        return false;
    }

    private void Check(string label, bool passed)
    {
        if (passed)
        {
            _passed++;
            Debug.Log("PASS: " + label);
        }
        else
        {
            _failed++;
            Debug.LogError("FAIL: " + label);
        }
    }
}