using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class GateResultBannerView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text reasonText;

    [Header("Look")]
    [SerializeField] private Color passedColor = new Color32(0x2F, 0x9E, 0x6B, 0xFF);
    [SerializeField] private Color caughtColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);
    [SerializeField, Min(0.05f)] private float popDuration = 0.25f;

    private CanvasGroup _group;
    private RectTransform _rect;
    private Coroutine _pop;

    private void Awake()
    {
        if (background == null || titleText == null || reasonText == null)
        {
            Debug.LogError("GateResultBannerView is missing a reference.", this);
            enabled = false;
            return;
        }

        _group = GetComponent<CanvasGroup>();
        _rect = (RectTransform)transform;

        _group.interactable = false;
        _group.blocksRaycasts = false;
        Hide();
    }

    public void Show(GateOutcome outcome, string reason)
    {
        if (_group == null)
        {
            return;
        }

        if (outcome == GateOutcome.InProgress)
        {
            Hide();
            return;
        }

        bool passed = outcome == GateOutcome.Passed;

        titleText.text = passed ? "PASS" : "CAUGHT";
        reasonText.text = reason ?? string.Empty;
        background.color = passed ? passedColor : caughtColor;
        _group.alpha = 1f;

        if (_pop != null)
        {
            StopCoroutine(_pop);
        }

        _pop = StartCoroutine(PopRoutine());
    }

    public void Hide()
    {
        if (_group == null)
        {
            return;
        }

        if (_pop != null)
        {
            StopCoroutine(_pop);
            _pop = null;
        }

        _group.alpha = 0f;
        _rect.localScale = Vector3.one;
    }

    private IEnumerator PopRoutine()
    {
        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popDuration);
            float scale = Mathf.LerpUnclamped(0.7f, 1f, EaseOutBack(t));
            _rect.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        _rect.localScale = Vector3.one;
        _pop = null;
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = t - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }
    
    public void ShowTimeUp(string reason)
    {
        if (_group == null)
        {
            return;
        }

        titleText.text = "TIME'S UP";
        reasonText.text = reason ?? string.Empty;
        background.color = caughtColor;
        _group.alpha = 1f;

        if (_pop != null)
        {
            StopCoroutine(_pop);
        }

        _pop = StartCoroutine(PopRoutine());
    }
}