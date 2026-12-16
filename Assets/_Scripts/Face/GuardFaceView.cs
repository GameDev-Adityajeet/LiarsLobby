using UnityEngine;
using UnityEngine.UI;

public class GuardFaceView : MonoBehaviour
{
    private const float EyeSize = 46f;
    private const float PupilSize = 22f;
    private const float EyeSpacing = 50f;
    private const float BrowY = 38f;
    private const float BrowWidth = 56f;
    private const float BrowHeight = 11f;
    private const float MouthY = -44f;
    private const float MouthHalfLength = 17f;
    private const float MouthBarWidth = 36f;
    private const float MouthBarHeight = 9f;
    private const float MouthAngle = 24f;
    private const float PupilTravel = 8f;

    private static readonly Color EyeColor = new Color(0.961f, 0.941f, 0.902f, 1f);
    private static readonly Color InkColor = new Color(0.078f, 0.067f, 0.122f, 1f);

    [SerializeField] private RectTransform root;
    [SerializeField] private Image suspicionFill;

    private readonly RectTransform[] _eyes = new RectTransform[2];
    private readonly RectTransform[] _pupils = new RectTransform[2];
    private readonly RectTransform[] _brows = new RectTransform[2];
    private readonly RectTransform[] _mouths = new RectTransform[2];

    private FaceModel _model;

    private void Awake()
    {
        if (root == null)
        {
            root = (RectTransform)transform;
        }

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;

            _eyes[side] = MakeCircle("Eye", root, new Vector2(sign * EyeSpacing, 0f), new Vector2(EyeSize, EyeSize), EyeColor);
            _pupils[side] = MakeCircle("Pupil", _eyes[side], Vector2.zero, new Vector2(PupilSize, PupilSize), InkColor);
            _brows[side] = MakeBar("Brow", root, new Vector2(sign * EyeSpacing, BrowY), new Vector2(BrowWidth, BrowHeight), 5);
            _mouths[side] = MakeBar("Mouth", root, new Vector2(sign * MouthHalfLength, MouthY), new Vector2(MouthBarWidth, MouthBarHeight), 4);
        }

        bool animate = !new PlayerPrefsMotionStore().ReduceMotion;
        _model = new FaceModel(System.Environment.TickCount, animate);
    }

    public void React(JuiceEvent juiceEvent)
    {
        if (_model != null)
        {
            _model.React(juiceEvent);
        }
    }

    private void Update()
    {
        if (_model == null)
        {
            return;
        }

        float suspicion = 0.5f;

        if (suspicionFill != null)
        {
            RectTransform bar = (RectTransform)suspicionFill.transform;

            suspicion = BarReader.Fraction(
                suspicionFill.type == Image.Type.Filled,
                suspicionFill.fillAmount,
                bar.anchorMin.x,
                bar.anchorMax.x);
        }

        _model.Update(Time.unscaledDeltaTime, suspicion);
        Apply(_model.Pose);
    }

    private void Apply(FacePose pose)
    {
        float open = Mathf.Clamp(pose.EyeOpen, 0.08f, 1.5f);

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;

            _eyes[side].sizeDelta = new Vector2(EyeSize, EyeSize * open);

            _pupils[side].sizeDelta = new Vector2(PupilSize, PupilSize * Mathf.Clamp(open, 0.2f, 1f));
            _pupils[side].anchoredPosition = new Vector2(pose.PupilX * PupilTravel, pose.PupilY * PupilTravel * 0.5f);

            _brows[side].anchoredPosition = new Vector2(sign * EyeSpacing, BrowY + pose.BrowRaise + (open - 1f) * 10f);
            _brows[side].localRotation = Quaternion.Euler(0f, 0f, sign * pose.BrowAngle);

            _mouths[side].anchoredPosition = new Vector2(sign * MouthHalfLength, MouthY);
            _mouths[side].localRotation = Quaternion.Euler(0f, 0f, sign * pose.MouthCurve * MouthAngle);
        }
    }

    private static RectTransform MakeCircle(string name, RectTransform parent, Vector2 position, Vector2 size, Color color)
    {
        return MakePart(name, parent, position, size, color, SpriteGenerator.GetRounded(64), Image.Type.Simple);
    }

    private static RectTransform MakeBar(string name, RectTransform parent, Vector2 position, Vector2 size, int radius)
    {
        return MakePart(name, parent, position, size, InkColor, SpriteGenerator.GetRounded(radius), Image.Type.Sliced);
    }

    private static RectTransform MakePart(
        string name,
        RectTransform parent,
        Vector2 position,
        Vector2 size,
        Color color,
        Sprite sprite,
        Image.Type type)
    {
        GameObject part = new GameObject(name, typeof(RectTransform), typeof(Image));
        part.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)part.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = part.GetComponent<Image>();
        image.sprite = sprite;
        image.type = type;
        image.color = color;
        image.raycastTarget = false;

        return rect;
    }
}