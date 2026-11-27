using System;

public static class TimerFormatter
{
    public static string Format(float seconds)
    {
        if (!float.IsFinite(seconds) || seconds < 0f)
        {
            seconds = 0f;
        }

        int total = (int)Math.Ceiling(seconds);
        int minutes = total / 60;
        int remainder = total % 60;

        return minutes + ":" + remainder.ToString("00");
    }
}