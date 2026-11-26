using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GuardView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image shapeImage;
    [SerializeField] private Image propImage;
    [SerializeField] private TMP_Text tellText;
    [SerializeField] private SpeechBubbleView speechBubble;

    private IShapeSpriteProvider _spriteProvider;
    private ITellAnimationSource _tellSource;
    private ProceduralShapeSpriteProvider _ownedProvider;

    private RectTransform _shapeRect;
    private RectTransform _propRect;
    private Vector2 _shapeBasePosition;
    private Vector2 _propBasePosition;
    private Color _propColor = Color.white;

    private readonly TellPose _pose = new TellPose();
    private ITellAnimation _animation;
    private float _animationTime;

    public GuardArchetypeSO Guard { get; private set; }

    private void Awake()
    {
        if (shapeImage == null || propImage == null || tellText == null || speechBubble == null)
        {
            Debug.LogError("GuardView is missing a reference. Check all four slots.", this);
            enabled = false;
            return;
        }

        _shapeRect = shapeImage.rectTransform;
        _propRect = propImage.rectTransform;
        _shapeBasePosition = _shapeRect.anchoredPosition;
        _propBasePosition = _propRect.anchoredPosition;

        shapeImage.preserveAspect = true;
        shapeImage.raycastTarget = false;
        propImage.preserveAspect = true;
        propImage.raycastTarget = false;
        propImage.enabled = false;
    }

    private void OnDestroy()
    {
        DisposeOwnedProvider();
    }

    private void Update()
    {
        if (_animation == null)
        {
            return;
        }

        _animationTime += Time.unscaledDeltaTime;
        ApplyPose();
    }

    public void Initialize(IShapeSpriteProvider spriteProvider, ITellAnimationSource tellSource)
    {
        DisposeOwnedProvider();

        _spriteProvider = spriteProvider;
        _tellSource = tellSource;
    }

    public void Show(GuardArchetypeSO guard)
    {
        if (guard == null)
        {
            Debug.LogError("GuardView.Show was given a null guard.", this);
            return;
        }

        EnsureDependencies();

        Guard = guard;

        shapeImage.sprite = _spriteProvider.Get(guard.Shape);
        shapeImage.color = guard.Color;
        tellText.text = BuildTellText(guard);

        _animation = ResolveAnimation(guard);
        _animationTime = 0f;
        ConfigureProp();
        ApplyPose();

        speechBubble.Show(guard.GreetingLine);
    }

    public void Say(string line)
    {
        speechBubble.Show(line);
    }

    private void EnsureDependencies()
    {
        if (_spriteProvider == null)
        {
            _ownedProvider = new ProceduralShapeSpriteProvider();
            _spriteProvider = _ownedProvider;
        }

        if (_tellSource == null)
        {
            _tellSource = TellAnimationLibrary.CreateDefault();
        }
    }

    private void DisposeOwnedProvider()
    {
        if (_ownedProvider != null)
        {
            _ownedProvider.Dispose();
            _ownedProvider = null;
        }
    }

    private ITellAnimation ResolveAnimation(GuardArchetypeSO guard)
    {
        foreach (TraitSO trait in guard.Traits)
        {
            if (trait != null)
            {
                return _tellSource.Get(trait.Tell);
            }
        }

        return _tellSource.Idle;
    }

    private static string BuildTellText(GuardArchetypeSO guard)
    {
        List<string> parts = new List<string>();

        foreach (TraitSO trait in guard.Traits)
        {
            if (trait != null && !string.IsNullOrWhiteSpace(trait.TellDescription))
            {
                parts.Add(trait.TellDescription);
            }
        }

        return parts.Count == 0 ? string.Empty : "tells: " + string.Join(", ", parts);
    }

    private void ConfigureProp()
    {
        if (!_animation.HasProp)
        {
            propImage.enabled = false;
            return;
        }

        propImage.sprite = _spriteProvider.Get(_animation.PropShape);
        _propColor = _animation.PropColor;
        propImage.color = _propColor;
        propImage.enabled = true;
    }

    private void ApplyPose()
    {
        _pose.Reset();
        _animation.Apply(_animationTime, _pose);

        _shapeRect.anchoredPosition = _shapeBasePosition + _pose.Offset;
        _shapeRect.localRotation = Quaternion.Euler(0f, 0f, _pose.Rotation);
        _shapeRect.localScale = new Vector3(_pose.Scale.x, _pose.Scale.y, 1f);

        if (!_animation.HasProp)
        {
            return;
        }

        _propRect.anchoredPosition = _propBasePosition + _pose.PropOffset;
        _propRect.localRotation = Quaternion.Euler(0f, 0f, _pose.PropRotation);
        _propRect.localScale = new Vector3(_pose.PropScale, _pose.PropScale, 1f);

        Color color = _propColor;
        color.a = _pose.PropAlpha;
        propImage.color = color;
    }
}