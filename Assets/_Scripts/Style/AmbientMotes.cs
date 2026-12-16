using UnityEngine;
using UnityEngine.UI;

public class AmbientMotes : MonoBehaviour
{
    [SerializeField] private RectTransform container;
    [SerializeField, Range(0, 60)] private int count = 24;
    [SerializeField] private Color tint = new Color(1f, 1f, 1f, 1f);

    private MoteField _field;
    private RectTransform[] _rects;
    private Image[] _images;

    private void Awake()
    {
        if (container == null)
        {
            Debug.LogError("AmbientMotes needs the Container reference.", this);
            return;
        }

        if (new PlayerPrefsMotionStore().ReduceMotion)
        {
            return;
        }

        _field = new MoteField(count, System.Environment.TickCount);
        _rects = new RectTransform[count];
        _images = new Image[count];

        for (int i = 0; i < count; i++)
        {
            GameObject mote = new GameObject("Mote", typeof(RectTransform), typeof(Image));
            mote.transform.SetParent(container, false);

            _rects[i] = (RectTransform)mote.transform;
            _images[i] = mote.GetComponent<Image>();
            _images[i].sprite = SpriteGenerator.GetGlow();
            _images[i].raycastTarget = false;
        }
    }

    private void Update()
    {
        if (_field == null)
        {
            return;
        }

        _field.Step(Time.unscaledDeltaTime);

        for (int i = 0; i < _field.Count; i++)
        {
            Vector2 position = new Vector2(_field.X(i), _field.Y(i));

            _rects[i].anchorMin = position;
            _rects[i].anchorMax = position;
            _rects[i].anchoredPosition = Vector2.zero;
            _rects[i].sizeDelta = new Vector2(_field.Size(i), _field.Size(i));

            _images[i].color = new Color(tint.r, tint.g, tint.b, _field.Alpha(i) * tint.a);
        }
    }
}