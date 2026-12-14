using System;
using Microsoft.Xna.Framework;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Shadow(RayDraw ray) {
        int count = ray.Count(42f, 32);
        Color dark = Color.Lerp(ray.Color, new Color(12, 8, 23), 0.85f);
        for (int i = 0; i < count; i++) {
            float cell = ray.Length / count;
            float x = i * cell;
            float drift = Wave(ray.Time * 3f + i * 1.3f) * ray.Width * 0.1f;
            float end = x + cell * (0.68f + 0.1f * Wave(ray.Time * 2f + i));
            float thickness = Math.Min(13f, ray.Width * 0.44f);
            ray.Stroke(x, drift, end, -drift, thickness, dark, 0.8f);
            ray.Stroke(x, drift - thickness * 0.5f, end, -drift - thickness * 0.5f,
                Math.Min(1.3f, ray.Width * 0.06f), ray.Color, 0.75f);
            ray.Stroke(x + cell * 0.12f, drift + thickness * 0.5f, end - cell * 0.1f, -drift + thickness * 0.5f,
                Math.Min(1f, ray.Width * 0.05f), ray.Color, 0.4f);
        }
    }
}
