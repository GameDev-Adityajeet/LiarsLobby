using UnityEngine;

public sealed class YawnTell : ITellAnimation
{
    private const float CyclePeriod = 4f;
    private const float YawnStart = 2.5f;
    private const float YawnLength = 1f;

    public bool HasProp => false;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => Color.white;

    public void Apply(float time, TellPose pose)
    {
        float cycle = Mathf.Repeat(time, CyclePeriod);
        float yawn = TellMath.Arc((cycle - YawnStart) / YawnLength);

        pose.Offset = new Vector2(0f, -16f + 20f * yawn);
        pose.Rotation = 2f * Mathf.Sin(time * 0.8f);
        pose.Scale = new Vector2(1f - 0.06f * yawn, 0.94f + 0.02f * Mathf.Sin(time) + 0.16f * yawn);
    }
}