using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Fire(RayDraw ray) {
        int count = ray.Count(17f);
        for (int i = 0; i < count; i++) {
            float phase = Wrap((i + ray.Random(i) * 0.4f) / count + ray.Time * 0.42f);
            float x = phase * ray.Length;
            float y = Wave(i * 4.1f + ray.Time * 5f) * ray.Width * 0.17f;
            float tongue = Math.Min(34f, ray.Length / count * 1.1f) * (0.6f + ray.Random(i + 90) * 0.5f);
            float height = Math.Min(18f, ray.Width * (0.3f + ray.Random(i + 50) * 0.28f));
            int frame = ((int)(ray.Time * 12f) + i) % 3;
            // Flame_0 is a palette atlas: crop only the orange row's occupied pixels.
            Rectangle source = frame == 0 ? new Rectangle(6, 0, 10, 10) : new Rectangle(frame * 22 + (frame == 1 ? 8 : 6), 0, 6, 8);
            ray.Sprite(TextureAssets.Flames[0], source, x, y, tongue, height, new Color(255, 220, 170), 0.45f + 0.4f * phase, true);
            if (i % 3 == 0) {
                float ember = Math.Min(4f, ray.Width * 0.12f);
                ray.Stroke(x - 2f, y * 1.6f, x + 2f, y * 1.6f - ember, ember * 0.5f, ray.Color, 0.6f);
            }
        }
    }
}
