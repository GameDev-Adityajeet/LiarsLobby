using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class EncounterController : MonoBehaviour
{
    [Header("Views")]
    [SerializeField] private GuardView guardView;
    [SerializeField] private SuspicionMeterView meterView;
    [SerializeField] private PlayerChoicePanel choicePanel;
    [SerializeField] private GateResultBannerView resultBanner;
    [SerializeField] private TMP_Text attemptsText;
    [SerializeField] private TMP_InputField freeTextInput;
    [SerializeField] private TMP_Text freeTextNote;

    private FreeTextBudget _freeTextBudget;
    public event System.Action FreeTextCapHit;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float replyReadSeconds = 1.4f;

    private EncounterService _service;
    private GateSession _session;
    private Coroutine _attemptRoutine;

    public GateSession Session => _session;
    public bool IsBusy { get; private set; }

    public event Action<GateSession> GateFinished;

    private void Awake()
    {
        if (guardView == null || meterView == null || choicePanel == null
            || resultBanner == null || attemptsText == null)
        {
            Debug.LogError("EncounterController is missing a reference. Check all five slots.", this);
            enabled = false;
            return;
        }

        choicePanel.Submitted += OnSubmitted;
    }

    private void OnDestroy()
    {
        if (choicePanel != null)
        {
            choicePanel.Submitted -= OnSubmitted;
        }
    }

    public void Initialize(EncounterService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public void BeginGate(
        GuardArchetypeSO guard,
        IReadOnlyList<ChipOption> claimOptions,
        IReadOnlyList<ChipOption> tacticOptions)
    {
        if (_service == null)
        {
            Debug.LogError("EncounterController.Initialize must be called before BeginGate.", this);
            return;
        }

        if (_attemptRoutine != null)
        {
            StopCoroutine(_attemptRoutine);
            _attemptRoutine = null;
        }

        _session = _service.StartGate(guard);
        IsBusy = false;

        resultBanner.Hide();
        guardView.Show(guard);
        meterView.Bind(_session.Meter);

        choicePanel.ShowClaims(claimOptions);
        choicePanel.ShowTactics(tacticOptions);
        choicePanel.SetInteractable(true);

        RefreshAttemptsText();
    }

    private void OnSubmitted(PlayerChoice choice)
    {
        if (_session == null || IsBusy || _session.IsFinished)
        {
            return;
        }

        _attemptRoutine = StartCoroutine(AttemptRoutine(_session, choice));
    }

    public void SetFreeTextBudget(FreeTextBudget budget)
    {
        _freeTextBudget = budget;
        RefreshFreeTextNote(string.Empty);
    }

    private string TakeFreeText()
    {
        if (freeTextInput == null)
        {
            return string.Empty;
        }

        string text = freeTextInput.text == null ? string.Empty : freeTextInput.text.Trim();
        freeTextInput.text = string.Empty;

        if (text.Length == 0)
        {
            return string.Empty;
        }

        if (ProfanityFilter.ContainsBannedWord(text))
        {
            RefreshFreeTextNote("Keep it clean! Your typed words were ignored.");
            return string.Empty;
        }

        if (_freeTextBudget == null || !_freeTextBudget.TryConsume())
        {
            RefreshFreeTextNote("No typed lies left today. Chips still work! (The Store has a demo ad for 3 more.)");

            if (_freeTextBudget != null && FreeTextCapHit != null)
            {
                FreeTextCapHit();
            }
            return string.Empty;
        }

        RefreshFreeTextNote(string.Empty);
        return text;
    }

    private void RefreshFreeTextNote(string message)
    {
        if (freeTextNote == null)
        {
            return;
        }

        if (message.Length > 0)
        {
            freeTextNote.text = message;
            return;
        }

        freeTextNote.text = _freeTextBudget == null
            ? string.Empty
            : "Typed lies left today: " + _freeTextBudget.Remaining;
    }
    
    private IEnumerator AttemptRoutine(GateSession session, PlayerChoice choice)
    {
        IsBusy = true;
        choicePanel.SetInteractable(false);

        string typedText = TakeFreeText();
        Task<GateAttemptOutcome> task = _service.SubmitAsync(session, choice, typedText);

        while (!task.IsCompleted)
        {
            yield return null;
        }

        if (task.IsFaulted || task.IsCanceled)
        {
            Debug.LogError("The attempt failed: " + task.Exception, this);
            IsBusy = false;
            choicePanel.SetInteractable(true);
            _attemptRoutine = null;
            yield break;
        }

        GateAttemptOutcome outcome = task.Result;

        guardView.Say(outcome.JudgeResult.GuardReply);
        RefreshAttemptsText();

        yield return new WaitForSecondsRealtime(replyReadSeconds);

        if (outcome.Evaluation.IsFinished)
        {
            ShowVerdict(session, outcome.Evaluation);
            GateFinished?.Invoke(session);
            _attemptRoutine = null;
            yield break;
        }

        choicePanel.ResetSelection();
        choicePanel.SetInteractable(true);
        IsBusy = false;
        _attemptRoutine = null;
    }

    private void ShowVerdict(GateSession session, GateEvaluation evaluation)
    {
        bool passed = evaluation.Outcome == GateOutcome.Passed;

        guardView.Say(passed ? session.Guard.PassLine : session.Guard.CaughtLine);
        resultBanner.Show(evaluation.Outcome, GateVerdictDescriber.Describe(evaluation));
    }

    private void RefreshAttemptsText()
    {
        if (_session == null || _session.IsFinished)
        {
            attemptsText.text = string.Empty;
            return;
        }

        int total = _session.AttemptsUsed + _session.AttemptsRemaining;
        attemptsText.text = "Attempt " + _session.NextAttemptNumber + "/" + total;
    }
    
    public bool IsPaused { get; set; }
    public bool IsAwaitingInput => _session != null && !_session.IsFinished && !IsBusy && !IsPaused;

    public void ShowTimeUp()
    {
        if (_session == null)
        {
            return;
        }

        if (_attemptRoutine != null)
        {
            StopCoroutine(_attemptRoutine);
            _attemptRoutine = null;
        }

        IsBusy = true;
        choicePanel.SetInteractable(false);
        attemptsText.text = string.Empty;

        guardView.Say(_session.Guard.CaughtLine);
        resultBanner.ShowTimeUp(GateVerdictDescriber.Describe(new GateEvaluation(GateOutcome.Caught, GateOutcomeReason.TimedOut)));
    }
}