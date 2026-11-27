using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class RunResultsView : MonoBehaviour, IRunResultsPresenter
{
    [Header("References")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private RectTransform rowsContainer;
    [SerializeField] private ResultRowView rowPrefab;
    [SerializeField] private TMP_Text memoryText;
    [SerializeField] private TMP_Text rewardsText;
    [SerializeField] private Button runAgainButton;

    [Header("Title colors")]
    [SerializeField] private Color vaultColor = new Color32(0x4C, 0xC3, 0x8A, 0xFF);
    [SerializeField] private Color completeColor = new Color32(0xF5, 0xF0, 0xE6, 0xFF);
    [SerializeField] private Color failedColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);

    [Header("Motion")]
    [SerializeField, Min(0.05f)] private float fadeSeconds = 0.3f;

    private CanvasGroup _group;
    private Action _onRunAgain;
    private Coroutine _fade;
    private bool _ready;
    private readonly List<GameObject> _rows = new List<GameObject>();

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();

        if (titleText == null || subtitleText == null || rowsContainer == null || rowPrefab == null
            || memoryText == null || rewardsText == null || runAgainButton == null)
        {
            Debug.LogError("RunResultsView is missing a reference. Check all seven slots.", this);
            return;
        }

        _ready = true;
        runAgainButton.onClick.AddListener(OnRunAgainClicked);
        Hide();
    }

    private void OnDestroy()
    {
        if (runAgainButton != null)
        {
            runAgainButton.onClick.RemoveListener(OnRunAgainClicked);
        }
    }

    public void Show(RunRecap recap, Action onRunAgain)
    {
        if (recap == null)
        {
            throw new ArgumentNullException(nameof(recap));
        }

        if (!_ready)
        {
            return;
        }

        StopFade();
        _onRunAgain = onRunAgain;

        titleText.text = recap.Title;
        titleText.color = ChooseTitleColor(recap);
        subtitleText.text = recap.Subtitle;

        BuildRows(recap.Gates);

        memoryText.text = recap.MemoryLines.Count > 0
            ? string.Join("\n", recap.MemoryLines)
            : "Nobody got the chance to remember you.";

        rewardsText.text = "Favors +" + recap.Reward.Favors + "     Rep +" + recap.Reward.Rep;

        runAgainButton.interactable = true;
        _group.interactable = true;
        _group.blocksRaycasts = true;

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);

        _fade = StartCoroutine(FadeIn());
    }

    public void Hide()
    {
        if (!_ready)
        {
            return;
        }

        StopFade();
        _onRunAgain = null;

        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;
    }

    private void OnRunAgainClicked()
    {
        Action callback = _onRunAgain;
        _onRunAgain = null;

        runAgainButton.interactable = false;
        callback?.Invoke();
    }

    private void BuildRows(IReadOnlyList<GateRecap> gates)
    {
        foreach (GameObject row in _rows)
        {
            if (row == null)
            {
                continue;
            }

            row.SetActive(false);
            Destroy(row);
        }

        _rows.Clear();

        foreach (GateRecap gate in gates)
        {
            ResultRowView row = Instantiate(rowPrefab, rowsContainer);
            row.Bind(gate);
            _rows.Add(row.gameObject);
        }
    }

    private Color ChooseTitleColor(RunRecap recap)
    {
        if (recap.VaultCracked)
        {
            return vaultColor;
        }

        return recap.EndReason == RunEndReason.AllGatesPlayed ? completeColor : failedColor;
    }

    private void StopFade()
    {
        if (_fade != null)
        {
            StopCoroutine(_fade);
            _fade = null;
        }
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;

        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            _group.alpha = Mathf.Clamp01(elapsed / fadeSeconds);
            yield return null;
        }

        _group.alpha = 1f;
        _fade = null;
    }
}