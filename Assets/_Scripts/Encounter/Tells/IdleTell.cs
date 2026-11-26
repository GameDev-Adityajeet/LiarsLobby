using UnityEngine;

public sealed class IdleTell : ITellAnimation
{
    public bool HasProp => false;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => Color.white;

    public void Apply(float time, TellPose pose)
    {
        pose.Scale = new Vector2(1f, 1f + 0.02f * Mathf.Sin(time * 1.5f));
    }
}