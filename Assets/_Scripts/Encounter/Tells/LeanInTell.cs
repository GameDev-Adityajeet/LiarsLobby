using UnityEngine;

public sealed class LeanInTell : ITellAnimation
{
    public bool HasProp => false;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => Color.white;

    public void Apply(float time, TellPose pose)
    {
        float lean = 0.5f + 0.5f * Mathf.Sin(time * 1.6f);
        float size = 1.02f + 0.06f * lean;

        pose.Scale = new Vector2(size, size);
        pose.Offset = new Vector2(0f, -4f - 8f * lean);
        pose.Rotation = 4f * Mathf.Sin(time * 2.5f);
    }
}