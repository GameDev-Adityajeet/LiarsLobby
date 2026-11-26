using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ProceduralShapeSpriteProvider : IShapeSpriteProvider, IDisposable
{
    private const int TextureSize = 256;

    private readonly Dictionary<GuardShape, Sprite> _cache = new Dictionary<GuardShape, Sprite>();

    public Sprite Get(GuardShape shape)
    {
        if (_cache.TryGetValue(shape, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Sprite sprite = Build(shape);
        _cache[shape] = sprite;
        return sprite;
    }

    public void Dispose()
    {
        foreach (Sprite sprite in _cache.Values)
        {
            if (sprite == null)
            {
                continue;
            }

            Texture2D texture = sprite.texture;
            DestroyObject(sprite);
            DestroyObject(texture);
        }

        _cache.Clear();
    }

    private static Sprite Build(GuardShape shape)
    {
        Texture2D texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
        texture.name = "Shape_" + shape;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color32[] pixels = new Color32[TextureSize * TextureSize];
        float pixelSize = 2f / TextureSize;

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                Vector2 point = new Vector2(
                    (x + 0.5f) / TextureSize * 2f - 1f,
                    (y + 0.5f) / TextureSize * 2f - 1f);

                float distance = ShapeDistance.Get(shape, point);
                float alpha = Mathf.Clamp01(0.5f - distance / pixelSize);

                pixels[y * TextureSize + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, TextureSize, TextureSize),
            new Vector2(0.5f, 0.5f),
            100f);

        sprite.name = "Sprite_" + shape;
        return sprite;
    }

    private static void DestroyObject(UnityEngine.Object target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            UnityEngine.Object.Destroy(target);
        }
        else
        {
            UnityEngine.Object.DestroyImmediate(target);
        }
    }
}