using System;

public static class BarReader
{
    // Reads how full a bar is, whichever way the bar was built:
    // a "Filled" image uses its Fill Amount, any other image is sized with its anchors.
    public static float Fraction(bool isFilledImage, float fillAmount, float anchorMinX, float anchorMaxX)
    {
        float value = isFilledImage ? fillAmount : anchorMaxX - anchorMinX;

        if (float.IsNaN(value) || value < 0f)
        {
            return 0f;
        }

        return value > 1f ? 1f : value;
    }
}