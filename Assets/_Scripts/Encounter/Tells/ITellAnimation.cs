using UnityEngine;

public interface ITellAnimation
{
    bool HasProp { get; }
    GuardShape PropShape { get; }
    Color PropColor { get; }

    void Apply(float time, TellPose pose);
}