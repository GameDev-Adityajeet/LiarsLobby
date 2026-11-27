using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SuspicionMeterView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text valueText;

    [Header("Look")]
    [SerializeField, Min(0.1f)] private float fillSpeed = 1.2f;
    [SerializeField, Range(0f, 1f)] private float dangerStart = 0.6f;
    [SerializeField] private Color calmColor = new Color32(0xF2, 0xA9, 0x3B, 0xFF);
    [SerializeField] private Color dangerColor = new Color32(0xE4, 0x57, 0x2E, 0xFF);

    private SuspicionMeter _meter;
    private RectTransform _fillRect;
    private float _displayed;

    private void Awake()
    {
        if (fill == null || valueText == null)
        {
            Debug.LogError("SuspicionMeterView is missing a reference. Check Fill and Value Text.", this);
            enabled = false;
            return;
        }

        _fillRect = fill.rectTransform;
        _fillRect.anchorMin = Vector2.zero;
        _fillRect.offsetMin = Vector2.zero;
        _fillRect.offsetMax = Vector2.zero;
    }

    private void Update()
    {
        if (_meter == null)
        {
            return;
        }

        float target = _meter.Normalized;

        if (Mathf.Approximately(_displayed, target))
        {
            return;
        }

        _displayed = Mathf.MoveTowards(_displayed, target, fillSpeed * Time.unscaledDeltaTime);
        Render();
    }

    public void Bind(SuspicionMeter meter)
    {
        if (_fillRect == null)
        {
            return;
        }

        _meter = meter;

        if (_meter == null)
        {
            return;
        }

        _displayed = _meter.Normalized;
        Render();
    }

    private void Render()
    {
        _fillRect.anchorMax = new Vector2(Mathf.Clamp01(_displayed), 1f);
        fill.color = Color.Lerp(calmColor, dangerColor, Mathf.InverseLerp(dangerStart, 1f, _displayed));
        valueText.text = Mathf.RoundToInt(Mathf.Lerp(_meter.Min, _meter.Max, _displayed)).ToString();
    }
}