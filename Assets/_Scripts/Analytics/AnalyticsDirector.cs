using System;
using System.Collections.Generic;

public interface ILlmObserver
{
    event Action<LlmOutcome> LlmCompleted;
}

public sealed class AnalyticsDirector : IDisposable
{
    private readonly RunFlow _flow;
    private readonly EncounterService _service;
    private readonly EventLogger _logger;
    private readonly ILlmObserver _llm;
    private readonly string _firstRunMode;
    private readonly IPlayerProgress _progress;

    private readonly List<JudgeSource> _gateSources = new List<JudgeSource>();
    private int _gateLatencyMs;
    private int _runsStarted;

    public AnalyticsDirector(
        RunFlow flow,
        EncounterService service,
        EventLogger logger,
        ILlmObserver llm,
        string firstRunMode,
        IPlayerProgress progress)
    {
        _flow = flow ?? throw new ArgumentNullException(nameof(flow));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        _llm = llm;
        _firstRunMode = string.IsNullOrEmpty(firstRunMode) ? "normal" : firstRunMode;

        _flow.RunStarted += OnRunStarted;
        _flow.GateStarted += OnGateStarted;
        _flow.GateCompleted += OnGateCompleted;
        _flow.RunCompleted += OnRunCompleted;
        _service.AttemptCompleted += OnAttemptCompleted;

        if (_llm != null)
        {
            _llm.LlmCompleted += OnLlmCompleted;
        }
    }

    public void Dispose()
    {
        _flow.RunStarted -= OnRunStarted;
        _flow.GateStarted -= OnGateStarted;
        _flow.GateCompleted -= OnGateCompleted;
        _flow.RunCompleted -= OnRunCompleted;
        _service.AttemptCompleted -= OnAttemptCompleted;

        if (_llm != null)
        {
            _llm.LlmCompleted -= OnLlmCompleted;
        }
    }

    private void OnRunStarted(RunSession run)
    {
        string mode = _runsStarted == 0 ? _firstRunMode : "normal";
        _runsStarted++;

        _logger.Log(AnalyticsEvents.RunStart(mode, _progress.Rep));
    }

    private void OnGateStarted(RunSession run, GuardArchetypeSO guard)
    {
        _gateSources.Clear();
        _gateLatencyMs = 0;
    }

    private void OnAttemptCompleted(GateAttemptOutcome outcome)
    {
        _gateSources.Add(outcome.JudgeResult.Source);
    }

    private void OnLlmCompleted(LlmOutcome outcome)
    {
        if (outcome == null)
        {
            return;
        }

        int latencyMs = (int)Math.Round(outcome.LatencySeconds * 1000f);
        _gateLatencyMs = Math.Max(_gateLatencyMs, latencyMs);

        if (!outcome.UsedLlm)
        {
            _logger.Log(AnalyticsEvents.FallbackUsed(outcome.FailReason ?? "unknown", latencyMs));
        }
    }

    private void OnGateCompleted(RunSession run, GateSession gate)
    {
        List<string> claims = new List<string>();
        List<string> tactics = new List<string>();

        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            claims.Add(attempt.Claim.Id);
            tactics.Add(attempt.Tactic.Id);
        }

        bool anyLlm = _gateSources.Contains(JudgeSource.Llm);
        bool anyFallback = _gateSources.Contains(JudgeSource.Fallback);
        string judgeType = anyLlm ? "llm" : (anyFallback ? "fallback" : "rule");

        _logger.Log(AnalyticsEvents.GateResult(
            gate.Guard.Id,
            gate.Evaluation.Outcome.ToString().ToLowerInvariant(),
            gate.Evaluation.Reason.ToString(),
            gate.Attempts.Count,
            string.Join("+", claims),
            string.Join("+", tactics),
            anyLlm || anyFallback,
            judgeType,
            _gateLatencyMs));
    }

    private void OnRunCompleted(RunSession run)
    {
        int passed = 0;
        int caught = 0;

        foreach (GateSession gate in run.FinishedGates)
        {
            if (gate.Evaluation.Outcome == GateOutcome.Passed)
            {
                passed++;
            }
            else
            {
                caught++;
            }
        }

        _logger.Log(AnalyticsEvents.RunEnd(
            run.EndReason.ToString(),
            passed,
            caught,
            run.VaultCracked,
            run.FinishedGates.Count));
    }
}