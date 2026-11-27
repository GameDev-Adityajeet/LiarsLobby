using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunController : MonoBehaviour
{
    [Header("Views")]
    [SerializeField] private EncounterController encounter;
    [SerializeField] private RunHudView hud;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float secondsBetweenGates = 2.5f;
    [SerializeField, Min(0f)] private float secondsBeforeNewRun = 6f;

    private RunFlow _flow;
    private IContentRepository<ClaimSO> _claims;
    private IContentRepository<TacticSO> _tactics;
    private IPlayerProgress _progress;
    private Coroutine _pending;

    private void Awake()
    {
        if (encounter == null || hud == null)
        {
            Debug.LogError("RunController is missing a reference. Check Encounter and Hud.", this);
        }
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    public void Initialize(
        RunFlow flow,
        IContentRepository<ClaimSO> claims,
        IContentRepository<TacticSO> tactics,
        IPlayerProgress progress)
    {
        if (encounter == null || hud == null)
        {
            Debug.LogError("RunController is missing a reference. Check Encounter and Hud.", this);
            return;
        }

        Unsubscribe();

        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        _progress = progress ?? throw new ArgumentNullException(nameof(progress));

        _flow.GateStarted += OnGateStarted;
        _flow.RunCompleted += OnRunCompleted;
        encounter.GateFinished += OnGateFinished;
    }

    public void StartRun()
    {
        if (_flow == null)
        {
            Debug.LogError("RunController.Initialize must be called before StartRun.", this);
            return;
        }

        CancelPending();

        _flow.StartRun();
        _flow.BeginNextGate();
    }

    private void OnGateStarted(RunSession run, GuardArchetypeSO guard)
    {
        hud.ShowGate(run.CurrentGateNumber, run.GateCount);

        List<ChipOption> claims = ChipOptionFactory.FromClaims(_claims.All, _progress.Rep);
        List<ChipOption> tactics = ChipOptionFactory.FromTactics(_tactics.All, _progress.Rep);

        encounter.BeginGate(guard, claims, tactics);
    }

    private void OnGateFinished(GateSession session)
    {
        _flow.CompleteGate(session);

        bool runIsOver = _flow.Current.Status == RunStatus.Completed;
        float delay = runIsOver ? secondsBeforeNewRun : secondsBetweenGates;

        CancelPending();
        _pending = StartCoroutine(ContinueAfter(delay, runIsOver));
    }

    private void OnRunCompleted(RunSession run)
    {
        LogRunSummary(run);
        Debug.Log("Next run starts in " + secondsBeforeNewRun + " seconds.");
    }

    private IEnumerator ContinueAfter(float seconds, bool startNewRun)
    {
        yield return new WaitForSecondsRealtime(seconds);

        _pending = null;

        if (startNewRun)
        {
            StartRun();
        }
        else
        {
            _flow.BeginNextGate();
        }
    }

    private void CancelPending()
    {
        if (_pending != null)
        {
            StopCoroutine(_pending);
            _pending = null;
        }
    }

    private void Unsubscribe()
    {
        if (_flow != null)
        {
            _flow.GateStarted -= OnGateStarted;
            _flow.RunCompleted -= OnRunCompleted;
        }

        if (encounter != null)
        {
            encounter.GateFinished -= OnGateFinished;
        }
    }

    private static void LogRunSummary(RunSession run)
    {
        List<string> parts = new List<string>();

        foreach (GateSession gate in run.FinishedGates)
        {
            string verdict = gate.Evaluation.Outcome == GateOutcome.Passed ? "PASS" : "CAUGHT";
            parts.Add(gate.Guard.DisplayName + " " + verdict);
        }

        Debug.Log("RUN COMPLETE: " + run.PassedCount + "/" + run.GateCount + " passed | " + string.Join(", ", parts));
    }
}