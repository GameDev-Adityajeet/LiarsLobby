using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResultsRevealer : MonoBehaviour, IRunResultsPresenter
{
    private const float PunchAmplitude = 0.15f;
    private const float StartScale = 0.9f;
    private const int CountTicks = 10;

    [SerializeField] private RunResultsView inner;
    [SerializeField] private RectTransform rowsContainer;
    [SerializeField] private TMP_Text rewardsText;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private ConfettiBurst confetti;

    private Coroutine _routine;
    private IAudioPlayer _audio;

    public void Show(RunRecap recap, Action onRunAgain)
    {
        if (recap == null)
        {
            throw new ArgumentNullException(nameof(recap));
        }

        if (inner == null)
        {
            Debug.LogError("ResultsRevealer needs the Inner (Run Results View) reference.", this);
            return;
        }

        StopReveal();
        inner.Show(recap, onRunAgain);

        if (rowsContainer == null || rewardsText == null || titleText == null)
        {
            return;
        }

        if (MotionProfile.For(new PlayerPrefsMotionStore().ReduceMotion).PunchScale <= 0f)
        {
            return;
        }

        _routine = StartCoroutine(RevealRoutine(recap));
    }

    public void Hide()
    {
        StopReveal();

        if (inner != null)
        {
            inner.Hide();
        }
    }

    private void OnDisable()
    {
        StopReveal();
    }

    private void StopReveal()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        if (titleText != null)
        {
            titleText.transform.localScale = Vector3.one;
        }
    }

    private IEnumerator RevealRoutine(RunRecap recap)
    {
        List<Transform> rows = CollectRows();
        RevealPlan plan = RevealPlan.Build(rows.Count);
        List<CanvasGroup> groups = new List<CanvasGroup>();

        foreach (Transform row in rows)
        {
            groups.Add(GetOrAddGroup(row));
            SetRowVisual(groups[groups.Count - 1], row, -1f);
        }

        rewardsText.text = RewardLine(0, 0);

        float elapsed = 0f;
        int nextTick = 0;
        int lastBucket = -1;
        bool confettiFired = false;

        while (elapsed < plan.Total)
        {
            elapsed += Time.unscaledDeltaTime;

            titleText.transform.localScale = Vector3.one
                * (1f + PunchAmplitude * PunchCurve.Value(elapsed / RevealPlan.TitleSeconds));

            for (int i = 0; i < rows.Count; i++)
            {
                float local = (elapsed - plan.RowStartTime(i)) / RevealPlan.RowSeconds;
                SetRowVisual(groups[i], rows[i], local);

                if (i == nextTick && local >= 0f)
                {
                    PlayTick();
                    nextTick++;
                }
            }

            float countT = (elapsed - plan.CountStart) / RevealPlan.CountSeconds;

            if (countT >= 0f)
            {
                rewardsText.text = RewardLine(
                    CountUp.Value(recap.Reward.Favors, countT),
                    CountUp.Value(recap.Reward.Rep, countT));

                int bucket = (int)(Easing.Clamp01(countT) * CountTicks);

                if (bucket != lastBucket)
                {
                    lastBucket = bucket;
                    PlayTick();
                }

                if (!confettiFired && recap.VaultCracked)
                {
                    confettiFired = true;

                    if (confetti != null)
                    {
                        confetti.Burst();
                    }
                }
            }

            yield return null;
        }

        for (int i = 0; i < rows.Count; i++)
        {
            SetRowVisual(groups[i], rows[i], 1f);
        }

        rewardsText.text = RewardLine(recap.Reward.Favors, recap.Reward.Rep);
        titleText.transform.localScale = Vector3.one;
        _routine = null;
    }

    private List<Transform> CollectRows()
    {
        List<Transform> rows = new List<Transform>();

        for (int i = 0; i < rowsContainer.childCount; i++)
        {
            Transform child = rowsContainer.GetChild(i);

            if (child.gameObject.activeSelf)
            {
                rows.Add(child);
            }
        }

        return rows;
    }

    private static CanvasGroup GetOrAddGroup(Transform row)
    {
        CanvasGroup group = row.GetComponent<CanvasGroup>();

        if (group == null)
        {
            group = row.gameObject.AddComponent<CanvasGroup>();
        }

        return group;
    }

    private static void SetRowVisual(CanvasGroup group, Transform row, float t)
    {
        if (t < 0f)
        {
            group.alpha = 0f;
            row.localScale = new Vector3(StartScale, StartScale, 1f);
            return;
        }

        float progress = Easing.Clamp01(t);
        float scale = Mathf.LerpUnclamped(StartScale, 1f, Easing.EaseOutBack(progress));

        group.alpha = progress;
        row.localScale = new Vector3(scale, scale, 1f);
    }

    private static string RewardLine(int favors, int rep)
    {
        return "Favors +" + favors + "     Rep +" + rep;
    }

    private void PlayTick()
    {
        if (_audio == null)
        {
            _audio = AudioManager.GetOrCreate();
        }

        _audio.Play(SoundId.ChipTap);
    }
}