using System;

public struct FacePose
{
    public float EyeOpen;
    public float PupilX;
    public float PupilY;
    public float BrowAngle;
    public float BrowRaise;
    public float MouthCurve;

    public FacePose(float eyeOpen, float pupilX, float pupilY, float browAngle, float browRaise, float mouthCurve)
    {
        EyeOpen = eyeOpen;
        PupilX = pupilX;
        PupilY = pupilY;
        BrowAngle = browAngle;
        BrowRaise = browRaise;
        MouthCurve = mouthCurve;
    }

    public static FacePose Lerp(FacePose a, FacePose b, float t)
    {
        if (float.IsNaN(t) || t < 0f)
        {
            t = 0f;
        }
        else if (t > 1f)
        {
            t = 1f;
        }

        return new FacePose(
            a.EyeOpen + (b.EyeOpen - a.EyeOpen) * t,
            a.PupilX + (b.PupilX - a.PupilX) * t,
            a.PupilY + (b.PupilY - a.PupilY) * t,
            a.BrowAngle + (b.BrowAngle - a.BrowAngle) * t,
            a.BrowRaise + (b.BrowRaise - a.BrowRaise) * t,
            a.MouthCurve + (b.MouthCurve - a.MouthCurve) * t);
    }
}

public static class FaceExpressions
{
    // How the guard looks for a suspicion level between 0 (calm) and 1 (very suspicious).
    public static FacePose FromSuspicion(float suspicion01)
    {
        float t = float.IsNaN(suspicion01) ? 0.5f : Math.Max(0f, Math.Min(1f, suspicion01));

        return new FacePose(
            1.00f + (0.55f - 1.00f) * t,
            0f,
            0f,
            -6f + (22f - -6f) * t,
            8f + (-4f - 8f) * t,
            0.5f + (-0.6f - 0.5f) * t);
    }

    public static FacePose ForEvent(JuiceEvent juiceEvent)
    {
        switch (juiceEvent)
        {
            case JuiceEvent.Hooked:
                return new FacePose(1.30f, 0f, -0.3f, -18f, 12f, 0.2f);

            case JuiceEvent.Annoyed:
                return new FacePose(0.45f, 0f, 0f, 32f, -6f, -0.9f);

            case JuiceEvent.Passed:
                return new FacePose(0.85f, 0f, 0f, -6f, 6f, 1.0f);

            case JuiceEvent.Caught:
                return new FacePose(0.60f, 0f, 0f, 24f, -4f, 1.0f);

            case JuiceEvent.VaultCracked:
                return new FacePose(1.40f, 0f, 0f, -22f, 14f, -0.5f);

            case JuiceEvent.TimeUp:
                return new FacePose(0.50f, 0f, 0f, 15f, 0f, -0.3f);

            default:
                throw new ArgumentOutOfRangeException(nameof(juiceEvent), "No expression for " + juiceEvent + ".");
        }
    }

    public static float DurationFor(JuiceEvent juiceEvent)
    {
        switch (juiceEvent)
        {
            case JuiceEvent.Caught:
            case JuiceEvent.Passed:
            case JuiceEvent.VaultCracked:
                return 1.6f;

            case JuiceEvent.TimeUp:
                return 1.2f;

            case JuiceEvent.Hooked:
            case JuiceEvent.Annoyed:
                return 0.9f;

            default:
                throw new ArgumentOutOfRangeException(nameof(juiceEvent), "No duration for " + juiceEvent + ".");
        }
    }
}

public sealed class FaceModel
{
    private const float MaxStep = 0.1f;
    private const float Follow = 12f;
    private const float BlinkSeconds = 0.14f;

    private readonly Random _random;
    private readonly bool _animate;
    private readonly float _phase;

    private FacePose _current;
    private FacePose _overlay;
    private float _overlayRemaining;
    private float _overlayDuration = 1f;
    private float _time;
    private float _untilBlink;
    private float _blinkRemaining;

    // The pose to draw: the smoothed expression, with a blink applied on top.
    public FacePose Pose
    {
        get
        {
            FacePose pose = _current;

            if (_blinkRemaining > 0f)
            {
                float progress = 1f - Math.Max(0f, _blinkRemaining) / BlinkSeconds;
                pose.EyeOpen *= Math.Abs(2f * progress - 1f);
            }

            return pose;
        }
    }

    public bool IsBlinking => _blinkRemaining > 0f;

    public FaceModel(int seed, bool animate)
    {
        _random = new Random(seed);
        _animate = animate;
        _phase = (float)(_random.NextDouble() * Math.PI * 2.0);
        _untilBlink = 2.5f + (float)_random.NextDouble() * 3.5f;
        _current = FaceExpressions.FromSuspicion(0.5f);
    }

    public void React(JuiceEvent juiceEvent)
    {
        _overlay = FaceExpressions.ForEvent(juiceEvent);
        _overlayDuration = FaceExpressions.DurationFor(juiceEvent);
        _overlayRemaining = _overlayDuration;
    }

    public void Update(float deltaSeconds, float suspicion01)
    {
        if (float.IsNaN(deltaSeconds) || float.IsInfinity(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        float dt = Math.Min(deltaSeconds, MaxStep);
        _time += dt;

        FacePose target = FaceExpressions.FromSuspicion(suspicion01);

        if (_animate)
        {
            target.PupilX = 0.5f * (float)Math.Sin(_time * 0.7f + _phase);
            target.PupilY = 0.25f * (float)Math.Sin(_time * 0.5f + _phase * 1.7f);
        }

        if (_overlayRemaining > 0f)
        {
            float k = _overlayRemaining / _overlayDuration;
            float weight = k * k * (3f - 2f * k);
            target = FacePose.Lerp(target, _overlay, weight);
            _overlayRemaining = Math.Max(0f, _overlayRemaining - dt);
        }

        _current = FacePose.Lerp(_current, target, 1f - (float)Math.Exp(-Follow * dt));

        if (_animate)
        {
            if (_blinkRemaining > 0f)
            {
                _blinkRemaining -= dt;
            }
            else
            {
                _untilBlink -= dt;

                if (_untilBlink <= 0f)
                {
                    _blinkRemaining = BlinkSeconds;
                    _untilBlink = 2.5f + (float)_random.NextDouble() * 3.5f;
                }
            }
        }
    }
}