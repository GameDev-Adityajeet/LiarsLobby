public static class TextLimiter
{
    public static string Clean(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string trimmed = text.Trim();

        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        return trimmed.Substring(0, maxLength).TrimEnd();
    }
}