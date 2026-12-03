using System;
using UnityEngine;
using UnityEngine.UI;

public class ConfettiBurst : MonoBehaviour
{
    private const float OriginY = 800f;

    private static readonly Color[] Palette =
    {
        new Color(0.298f, 0.765f, 0.541f, 1f),
        new Color(0.949f, 0.663f, 0.231f, 1f),
        new Color(0.894f, 0.341f, 0.180f, 1f),
        new Color(0.961f, 0.941f, 0.902f, 1f),
        new Color(0.357f, 0.553f, 0.937f, 1f)
    };

    [SerializeField] private RectTransform container;
    [SerializeField, Min(10)] private int pieces = 48;

    private ConfettiSimulator _simulator;
    private RectTransform[] _rects;
    private Image[] _images;
    private bool[] _shown;

    private void Awake()
    {
        if (container == null)
        {
            Debug.LogError("ConfettiBurst needs the Container reference.", this);
            return;
        }

        _simulator = new ConfettiSimulator(pieces);
        _rects = new RectTransform[pieces];
        _images = new Image[pieces];
        _shown = new bool[pieces];

        for (int i = 0; i < pieces; i++)
        {
            GameObject piece = new GameObject("ConfettiPiece", typeof(RectTransform), typeof(Image));
            piece.transform.SetParent(container, false);

            _rects[i] = (RectTransform)piece.transform;
            _rects[i].sizeDelta = new Vector2(22f, 14f);

            _images[i] = piece.GetComponent<Image>();
            _images[i].raycastTarget = false;

            piece.SetActive(false);
        }
    }

    public void Burst()
    {
        if (_simulator == null)
        {
            return;
        }

        _simulator.Burst(pieces, 0f, OriginY, Environment.TickCount);
    }

    private void Update()
    {
        if (_simulator == null)
        {
            return;
        }

        _simulator.Step(Time.unscaledDeltaTime);

        for (int i = 0; i < pieces; i++)
        {
            bool active = _simulator.IsActive(i);

            if (!active)
            {
                if (_shown[i])
                {
                    _images[i].gameObject.SetActive(false);
                    _shown[i] = false;
                }

                continue;
            }

            if (!_shown[i])
            {
                _images[i].gameObject.SetActive(true);
                _shown[i] = true;
            }

            _rects[i].anchoredPosition = new Vector2(_simulator.X(i), _simulator.Y(i));
            _rects[i].localRotation = Quaternion.Euler(0f, 0f, _simulator.Rotation(i));

            Color color = Palette[_simulator.ColorIndex(i) % Palette.Length];
            color.a = _simulator.Alpha(i);
            _images[i].color = color;
        }
    }
}