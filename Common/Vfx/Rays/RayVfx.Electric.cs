using System;
using Microsoft.Xna.Framework;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Electric(RayDraw ray) {
        int count = ray.Count(22f, 64);
        int tick = (int)(ray.Time * 14f);
        float thickness = Math.Min(1.6f, ray.Width * 0.1f);
        float previousY = 0f;
        for (int i = 1; i <= count; i++) {
            float x = ray.Length * i / count;
            float y = i == count ? 0f : (Noise(ray.Seed ^ tick, i) - 0.5f) * ray.Width * 0.64f;
            float previousX = ray.Length * (i - 1) / count;
            ray.Stroke(previousX, previousY, x, y, thickness, ray.Color, 0.88f);
            if (i % 4 == 2) {
                float forkX = Math.Min(ray.Length, x + Math.Min(22f, ray.Length / count * 0.8f));
                float forkY = Math.Clamp(y + (i % 8 == 2 ? -1f : 1f) * ray.Width * 0.25f, -ray.Width * 0.4f, ray.Width * 0.4f);
                ray.Stroke(x, y, forkX, forkY, thickness * 0.65f, ray.Color, 0.5f);
            }
            previousY = y;
        }
    }
}
