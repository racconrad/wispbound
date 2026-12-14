using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Prism(RayDraw ray) {
        // One uninterrupted texture strip avoids seams between fractured accents.
        ray.Sprite(TextureAssets.Extra[197], new Rectangle(0, 120, 256, 16), ray.Length * 0.5f, 0f,
            ray.Length, Math.Min(3f, ray.Width * 0.16f), ray.Color, 0.48f);
        int count = ray.Count(32f, 36);
        for (int i = 0; i < count; i++) {
            float cell = ray.Length / count;
            float x = (i + 0.5f) * cell;
            for (int band = 0; band < 3; band++) {
                Color tint = band == 0 ? new Color(180, 115, 240) : band == 1 ? new Color(100, 225, 190) : new Color(245, 170, 95);
                float y = (band - 1) * ray.Width * 0.18f;
                float shift = Wave(ray.Time * 2f + i * 0.8f + band) * ray.Width * 0.035f;
                ray.Stroke(x - cell * 0.35f, y + shift, x + cell * 0.35f, y - shift,
                    Math.Min(1.3f, ray.Width * 0.07f), Color.Lerp(tint, ray.Color, 0.18f), 0.65f);
            }
        }
    }
}
