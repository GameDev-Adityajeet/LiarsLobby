using UnityEngine;

public sealed class EyesCoinTell : ITellAnimation
{
    public bool HasProp => true;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => new Color32(0xFF, 0xD7, 0x4A, 0xFF);

    public void Apply(float time, TellPose pose)
    {
        float wave = Mathf.Sin(time * 3f);

        pose.Rotation = -5f + 2f * wave;
        pose.Offset = new Vector2(6f + 4f * wave, 0f);

        pose.PropOffset = new Vector2(230f, 110f + 12f * wave);
        pose.PropScale = 1f + 0.15f * Mathf.Sin(time * 6f);
    }
}