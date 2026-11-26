using UnityEngine;

public sealed class SaluteTell : ITellAnimation
{
    private const float SnapPeriod = 2.4f;
    private const float SnapLength = 0.35f;

    public bool HasProp => false;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => Color.white;

    public void Apply(float time, TellPose pose)
    {
        float snap = TellMath.Arc(Mathf.Repeat(time, SnapPeriod) / SnapLength);

        pose.Scale = new Vector2(0.96f, 1.06f + 0.03f * snap);
        pose.Rotation = -12f * snap;
        pose.Offset = new Vector2(10f * snap, 0f);
    }
}