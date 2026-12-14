using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Frost(RayDraw ray) {
        int count = ray.Count(35f, 30);
        float tipLength = Math.Min(ray.Length * 0.4f, 56f);
        ray.Sprite(TextureAssets.Extra[91], null, ray.Length - tipLength * 0.5f, 0f,
            tipLength, Math.Min(9f, ray.Width * 0.55f), ray.Color, 0.9f, true);
        for (int i = 0; i < count; i++) {
            float phase = Wrap((float)i / count + ray.Time * 0.2f);
            float x = phase * ray.Length;
            float y = (i % 2 == 0 ? -1f : 1f) * ray.Width * (0.18f + 0.13f * ray.Random(i));
            float size = Math.Min(ray.Length * 0.15f, 9f + 10f * ray.Random(i + 30));
            ray.Sprite(TextureAssets.Extra[91], null, x, y, size, Math.Min(3f, ray.Width * 0.13f),
                Color.Lerp(ray.Color, new Color(220, 240, 255), 0.2f), 0.45f + ray.Random(i + 70) * 0.3f, true);
        }
    }
}
