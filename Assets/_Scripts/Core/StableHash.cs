public static class StableHash
{
    private const uint OffsetBasis = 2166136261;
    private const uint Prime = 16777619;

    public static int Compute(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        uint hash = OffsetBasis;

        unchecked
        {
            for (int i = 0; i < text.Length; i++)
            {
                hash ^= text[i];
                hash *= Prime;
            }
        }

        return (int)(hash & 0x7FFFFFFF);
    }
}