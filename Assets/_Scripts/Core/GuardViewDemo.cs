using System;
using System.Collections;
using UnityEngine;

public class GuardViewDemo : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private GuardView guardView;

    private void Start()
    {
        StartCoroutine(CycleGuards());
    }

    private IEnumerator CycleGuards()
    {
        while (true)
        {
            foreach (GuardArchetypeSO guard in library.Guards.All)
            {
                guardView.Show(guard);
                yield return new WaitForSeconds(3f);

                guardView.Say(guard.PassLine);
                yield return new WaitForSeconds(1.5f);

                guardView.Say(guard.CaughtLine);
                yield return new WaitForSeconds(1.5f);
            }
        }
    }

    [ContextMenu("Run Checks")]
    private void RunChecks()
    {
        TellAnimationLibrary tells = TellAnimationLibrary.CreateDefault();

        bool everyTellHasItsOwn = true;

        foreach (TellType type in Enum.GetValues(typeof(TellType)))
        {
            if (tells.Get(type) == tells.Idle)
            {
                everyTellHasItsOwn = false;
            }
        }

        Check("Every tell type has its own animation", everyTellHasItsOwn);
        Check("Every tell stays in safe, finite bounds", AllTellsStayInBounds(tells));
        Check("A tell gives the same pose for the same time", AllTellsAreRepeatable(tells));

        Check("Only the coin and preen tells use a prop",
            tells.Get(TellType.EyesCoin).HasProp
            && tells.Get(TellType.Preen).HasProp
            && !tells.Get(TellType.Twitch).HasProp
            && !tells.Get(TellType.Yawn).HasProp
            && !tells.Get(TellType.Salute).HasProp
            && !tells.Get(TellType.LeanIn).HasProp);

        TellAnimationLibrary empty = new TellAnimationLibrary();
        Check("An empty library falls back to the idle tell", empty.Get(TellType.Yawn) == empty.Idle);

        ProceduralShapeSpriteProvider shapes = new ProceduralShapeSpriteProvider();
        bool solidAndClear = true;

        foreach (GuardShape shape in Enum.GetValues(typeof(GuardShape)))
        {
            Texture2D texture = shapes.Get(shape).texture;

            bool ok = texture.GetPixel(128, 128).a > 0.99f
                && texture.GetPixel(0, 0).a < 0.01f
                && texture.GetPixel(255, 255).a < 0.01f;

            if (!ok)
            {
                Debug.LogError("Bad shape: " + shape);
                solidAndClear = false;
            }
        }

        Check("Every shape is solid in the middle and clear in the corners", solidAndClear);
        Check("Asking for the same shape twice gives the same sprite",
            shapes.Get(GuardShape.Circle) == shapes.Get(GuardShape.Circle));

        Texture2D triangle = shapes.Get(GuardShape.Triangle).texture;
        Check("The triangle points up",
            triangle.GetPixel(50, 70).a > 0.99f && triangle.GetPixel(50, 200).a < 0.01f);

        shapes.Dispose();
        Check("A disposed provider can build sprites again", shapes.Get(GuardShape.Square) != null);
        shapes.Dispose();

        Debug.Log("Guard view checks finished. If you see no red FAIL lines, everything works.");
    }

    private static bool AllTellsStayInBounds(TellAnimationLibrary tells)
    {
        TellPose pose = new TellPose();

        foreach (TellType type in Enum.GetValues(typeof(TellType)))
        {
            ITellAnimation animation = tells.Get(type);

            for (float time = 0f; time <= 30f; time += 0.05f)
            {
                pose.Reset();
                animation.Apply(time, pose);

                if (!IsSafe(pose))
                {
                    Debug.LogError("Unsafe pose from " + type + " at time " + time);
                    return false;
                }
            }
        }

        return true;
    }

    private static bool AllTellsAreRepeatable(TellAnimationLibrary tells)
    {
        TellPose first = new TellPose();
        TellPose second = new TellPose();

        foreach (TellType type in Enum.GetValues(typeof(TellType)))
        {
            ITellAnimation animation = tells.Get(type);

            first.Reset();
            second.Reset();
            animation.Apply(1.23f, first);
            animation.Apply(1.23f, second);

            if (first.Offset != second.Offset
                || first.Rotation != second.Rotation
                || first.Scale != second.Scale
                || first.PropOffset != second.PropOffset
                || first.PropScale != second.PropScale)
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsSafe(TellPose pose)
    {
        float[] values =
        {
            pose.Offset.x, pose.Offset.y, pose.Rotation, pose.Scale.x, pose.Scale.y,
            pose.PropOffset.x, pose.PropOffset.y, pose.PropRotation, pose.PropScale, pose.PropAlpha
        };

        foreach (float value in values)
        {
            if (!float.IsFinite(value))
            {
                return false;
            }
        }

        return Mathf.Abs(pose.Offset.x) < 60f
            && Mathf.Abs(pose.Offset.y) < 60f
            && Mathf.Abs(pose.Rotation) < 30f
            && pose.Scale.x > 0.5f && pose.Scale.x < 1.5f
            && pose.Scale.y > 0.5f && pose.Scale.y < 1.5f
            && pose.PropScale > 0f
            && pose.PropAlpha >= 0f && pose.PropAlpha <= 1f;
    }

    private static void Check(string label, bool passed)
    {
        if (passed)
        {
            Debug.Log("PASS: " + label);
        }
        else
        {
            Debug.LogError("FAIL: " + label);
        }
    }
}