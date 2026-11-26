using UnityEngine;

public sealed class TellPose
{
    public Vector2 Offset;
    public float Rotation;
    public Vector2 Scale = Vector2.one;

    public Vector2 PropOffset;
    public float PropRotation;
    public float PropScale = 1f;
    public float PropAlpha = 1f;

    public void Reset()
    {
        Offset = Vector2.zero;
        Rotation = 0f;
        Scale = Vector2.one;
        PropOffset = Vector2.zero;
        PropRotation = 0f;
        PropScale = 1f;
        PropAlpha = 1f;
    }
}