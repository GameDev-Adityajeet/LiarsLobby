using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateSceneBootstrap : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private GameBalanceSO balance;

    [Header("Scene")]
    [SerializeField] private EncounterController encounter;

    [Header("Playtest settings")]
    [SerializeField, Min(0)] private int playerRep = 0;
    [SerializeField, Min(0.5f)] private float secondsBetweenGates = 3f;

    private int _guardIndex;

    private void Start()
    {
        if (library == null || balance == null || encounter == null)
        {
            Debug.LogError("GateSceneBootstrap is missing a reference.", this);
            return;
        }

        if (library.Guards.All.Count == 0)
        {
            Debug.LogError("The Content Library has no guards.", this);
            return;
        }

        IJudge judge = new RuleJudge(new CannedReplyProvider());
        SuspicionCalculator calculator = new SuspicionCalculator(SuspicionRuleSet.CreateDefault(balance));
        GateRules rules = GateRules.FromBalance(balance);
        IGateOutcomeEvaluator evaluator = new GateOutcomeEvaluator(rules);

        EncounterService service = new EncounterService(
            judge,
            calculator,
            rules,
            evaluator,
            library.Claims,
            library.Tactics,
            new NullLieLedger());

        encounter.Initialize(service);
        encounter.GateFinished += OnGateFinished;

        StartNextGate();
    }

    private void OnDestroy()
    {
        if (encounter != null)
        {
            encounter.GateFinished -= OnGateFinished;
        }
    }

    private void OnGateFinished(GateSession session)
    {
        StartCoroutine(NextGateAfterDelay());
    }

    private IEnumerator NextGateAfterDelay()
    {
        yield return new WaitForSecondsRealtime(secondsBetweenGates);
        StartNextGate();
    }

    private void StartNextGate()
    {
        IReadOnlyList<GuardArchetypeSO> guards = library.Guards.All;
        GuardArchetypeSO guard = guards[_guardIndex % guards.Count];
        _guardIndex++;

        List<ChipOption> claims = ChipOptionFactory.FromClaims(library.Claims.All, playerRep);
        List<ChipOption> tactics = ChipOptionFactory.FromTactics(library.Tactics.All, playerRep);

        encounter.BeginGate(guard, claims, tactics);
    }
}