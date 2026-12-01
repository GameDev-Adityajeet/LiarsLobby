using UnityEngine;

[RequireComponent(typeof(ChipView))]
public class ChipPop : MonoBehaviour
{
    [SerializeField, Min(0f)] private float amplitude = 0.12f;
    [SerializeField, Min(0.05f)] private float seconds = 0.3f;

    private ChipView _chip;
    private RectTransform _rect;
    private bool _wasSelected;
    private float _elapsed = -1f;

    private void Awake()
    {
        _chip = GetComponent<ChipView>();
        _rect = (RectTransform)transform;
    }

    private void OnDisable()
    {
        _elapsed = -1f;

        if (_rect != null)
        {
            _rect.localScale = Vector3.one;
        }
    }

    private void Update()
    {
        bool selected = _chip.IsSelected;

        if (selected && !_wasSelected)
        {
            _elapsed = 0f;
        }

        _wasSelected = selected;

        if (_elapsed < 0f)
        {
            return;
        }

        _elapsed += Time.unscaledDeltaTime;
        float t = _elapsed / seconds;

        if (t >= 1f)
        {
            _rect.localScale = Vector3.one;
            _elapsed = -1f;
            return;
        }

        float scale = 1f + amplitude * PunchCurve.Value(t);
        _rect.localScale = new Vector3(scale, scale, 1f);
    }
}