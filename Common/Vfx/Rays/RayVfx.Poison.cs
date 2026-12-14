using System;
using Microsoft.Xna.Framework;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Poison(RayDraw ray) {
        int count = ray.Count(23f, 40);
        float edge = Math.Min(1.25f, ray.Width * 0.08f);
        for (int i = 0; i < count; i++) {
            float phase = Wrap((float)i / count + ray.Time * 0.14f);
            float x = phase * ray.Length;
            float y = Wave(phase * 15f + ray.Time * 1.6f) * ray.Width * 0.19f;
            float radius = Math.Min(4f, Math.Min(ray.Length * 0.08f, ray.Width * 0.13f)) * (0.6f + ray.Random(i));
            if (i % 3 == 0) {
                float pulse = 0.65f + 0.35f * Wrap(ray.Time * 0.9f + ray.Random(i));
                radius *= pulse;
                ray.Stroke(x - radius, y, x, y - radius, edge, ray.Color, 0.6f);
                ray.Stroke(x, y - radius, x + radius, y, edge, ray.Color, 0.6f);
                ray.Stroke(x + radius, y, x, y + radius, edge, ray.Color, 0.4f);
                ray.Stroke(x, y + radius, x - radius, y, edge, ray.Color, 0.4f);
            } else {
                ray.Stroke(x - radius, y + radius * 0.3f, x + radius, y - radius * 0.3f,
                    radius, ray.Color, 0.6f + ray.Random(i + 90) * 0.25f);
            }
        }
    }
}
