using System.Collections.Generic;
using UnityEngine;

public static class SpriteGenerator
{
    private const int GlowSize = 128;

    private static readonly Dictionary<int, Sprite> Rounded = new Dictionary<int, Sprite>();
    private static Sprite _glow;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Rounded.Clear();
        _glow = null;
    }

    public static Sprite GetRounded(int radius)
    {
        radius = Mathf.Clamp(radius, 4, 64);

        Sprite cached;

        if (Rounded.TryGetValue(radius, out cached) && cached != null)
        {
            return cached;
        }

        int size = radius * 2 + 2;
        Color32[] pixels = new Color32[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                byte alpha = (byte)Mathf.RoundToInt(SpritePixels.RoundedRectAlpha(x, y, size, radius) * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }

        Sprite sprite = Build(pixels, size, size, new Vector4(radius, radius, radius, radius));
        Rounded[radius] = sprite;
        return sprite;
    }

    public static Sprite GetGlow()
    {
        if (_glow != null)
        {
            return _glow;
        }

        Color32[] pixels = new Color32[GlowSize * GlowSize];

        for (int y = 0; y < GlowSize; y++)
        {
            for (int x = 0; x < GlowSize; x++)
            {
                byte alpha = (byte)Mathf.RoundToInt(SpritePixels.RadialAlpha(x, y, GlowSize) * 255f);
                pixels[y * GlowSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        _glow = Build(pixels, GlowSize, GlowSize, Vector4.zero);
        return _glow;
    }

    public static Sprite BuildGradient(Color top, Color bottom)
    {
        const int Width = 2;
        const int Height = 256;

        Color32[] pixels = new Color32[Width * Height];

        for (int y = 0; y < Height; y++)
        {
            float t = SpritePixels.VerticalT(y, Height);
            Color32 color = Color.Lerp(bottom, top, t);

            for (int x = 0; x < Width; x++)
            {
                pixels[y * Width + x] = color;
            }
        }

        return Build(pixels, Width, Height, Vector4.zero);
    }

    private static Sprite Build(Color32[] pixels, int width, int height, Vector4 border)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }
}