using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GlowImage : MonoBehaviour
{
    [SerializeField] private Color tint = new Color(0.949f, 0.663f, 0.231f, 0.25f);
    [SerializeField, Min(0f)] private float pulseSpeed = 0.8f;
    [SerializeField, Range(0f, 1f)] private float pulseDepth = 0.25f;

    private Image _image;
    private bool _animate;

    private void Awake()
    {
        _image = GetComponent<Image>();

        if (_image == null)
        {
            return;
        }

        _image.sprite = SpriteGenerator.GetGlow();
        _image.type = Image.Type.Simple;
        _image.raycastTarget = false;
        _image.color = tint;

        _animate = pulseSpeed > 0f && !new PlayerPrefsMotionStore().ReduceMotion;
    }

    private void Update()
    {
        if (!_animate || _image == null)
        {
            return;
        }

        float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * pulseSpeed * 6.2831853f);
        float factor = 1f - pulseDepth * wave;

        _image.color = new Color(tint.r, tint.g, tint.b, tint.a * factor);
    }
}