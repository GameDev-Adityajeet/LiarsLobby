using UnityEngine;

public sealed class PreenTell : ITellAnimation
{
    public bool HasProp => true;
    public GuardShape PropShape => GuardShape.Diamond;
    public Color PropColor => new Color32(0xFF, 0xE6, 0xF7, 0xFF);

    public void Apply(float time, TellPose pose)
    {
        pose.Rotation = 8f * Mathf.Sin(time * 2.2f);
        pose.Offset = new Vector2(0f, 6f * Mathf.Sin(time * 4.4f));

        float twinkle = Mathf.Abs(Mathf.Sin(time * 3.5f));

        pose.PropOffset = new Vector2(-200f, 130f);
        pose.PropRotation = time * 90f;
        pose.PropScale = 0.6f + 0.5f * twinkle;
        pose.PropAlpha = 0.5f + 0.5f * twinkle;
    }
}