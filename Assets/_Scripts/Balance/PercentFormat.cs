using System.Globalization;

public static class PercentFormat
{
    public static string Format(double value)
    {
        return value.ToString("0.0", CultureInfo.InvariantCulture) + "%";
    }
}