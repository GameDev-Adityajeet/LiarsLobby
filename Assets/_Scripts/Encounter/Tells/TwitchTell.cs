using UnityEngine;

public sealed class TwitchTell : ITellAnimation
{
    private const float BurstPeriod = 1.4f;
    private const float BurstLength = 0.25f;

    public bool HasProp => false;
    public GuardShape PropShape => GuardShape.Circle;
    public Color PropColor => Color.white;

    public void Apply(float time, TellPose pose)
    {
        pose.Offset = new Vector2(14f * Mathf.Sin(time * 1.8f), 0f);
        pose.Rotation = 3f * Mathf.Sin(time * 1.8f + 1f);

        if (Mathf.Repeat(time, BurstPeriod) < BurstLength)
        {
            float t = time * 40f;

            pose.Offset += new Vector2(TellMath.Noise(t, 0.1f) * 12f, TellMath.Noise(t, 7.7f) * 8f);
            pose.Rotation += TellMath.Noise(t, 3.3f) * 5f;
        }
    }
}