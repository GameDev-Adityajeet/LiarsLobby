using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField, Range(0.8f, 1f)] private float pressedScale = 0.94f;
    [SerializeField, Min(0.01f)] private float returnSeconds = 0.18f;

    private Button _button;
    private RectTransform _rect;
    private bool _pressed;
    private bool _returning;
    private float _from = 1f;
    private float _elapsed;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _rect = (RectTransform)transform;
    }

    private void OnDisable()
    {
        _pressed = false;
        _returning = false;

        if (_rect != null)
        {
            _rect.localScale = Vector3.one;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_button == null || !_button.interactable)
        {
            return;
        }

        _pressed = true;
        _returning = false;
        SetScale(pressedScale);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    private void Release()
    {
        if (!_pressed)
        {
            return;
        }

        _pressed = false;
        _from = _rect.localScale.x;
        _elapsed = 0f;
        _returning = true;
    }

    private void Update()
    {
        if (!_returning)
        {
            return;
        }

        _elapsed += Time.unscaledDeltaTime;
        float t = Easing.Clamp01(_elapsed / returnSeconds);

        SetScale(Mathf.LerpUnclamped(_from, 1f, Easing.EaseOutBack(t)));

        if (t >= 1f)
        {
            _returning = false;
            SetScale(1f);
        }
    }

    private void SetScale(float scale)
    {
        _rect.localScale = new Vector3(scale, scale, 1f);
    }
}