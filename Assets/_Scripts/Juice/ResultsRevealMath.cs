using System;

public static class CountUp
{
    public static int Value(int target, float t)
    {
        if (target <= 0)
        {
            return 0;
        }

        float eased = Easing.EaseOutQuad(t);
        int value = (int)Math.Round(target * eased);

        return Math.Max(0, Math.Min(target, value));
    }
}

public sealed class RevealPlan
{
    public const float TitleSeconds = 0.4f;
    public const float FirstRowStart = 0.35f;
    public const float RowStagger = 0.15f;
    public const float RowSeconds = 0.3f;
    public const float CountSeconds = 0.8f;
    public const float TailSeconds = 0.1f;

    public int RowCount { get; }
    public float CountStart { get; }
    public float Total { get; }

    private RevealPlan(int rowCount)
    {
        RowCount = rowCount;

        float lastRowEnd = rowCount == 0
            ? FirstRowStart
            : RowStartTime(rowCount - 1, FirstRowStart) + RowSeconds;

        CountStart = lastRowEnd;
        Total = CountStart + CountSeconds + TailSeconds;
    }

    public static RevealPlan Build(int rowCount)
    {
        if (rowCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rowCount), "The row count cannot be negative.");
        }

        return new RevealPlan(rowCount);
    }

    public float RowStartTime(int index)
    {
        if (index < 0 || index >= RowCount)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "That row does not exist.");
        }

        return RowStartTime(index, FirstRowStart);
    }

    private static float RowStartTime(int index, float first)
    {
        return first + index * RowStagger;
    }
}