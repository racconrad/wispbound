using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Rays;

internal enum RayStyle { Neutral, Electric, Fire, Frost, Poison, Shadow, Prism }

internal static partial class RayVfx
{
    public static void Draw(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float strength, RayStyle style, int seed = 0) {
        if (Main.dedServ || batch is null || !Finite(from) || !Finite(to) ||
            !float.IsFinite(width) || !float.IsFinite(strength) || width <= 0f || strength <= 0f)
            return;
        if ((uint)style > (uint)RayStyle.Prism) style = RayStyle.Neutral;
        Vector2 delta = to - from;
        double distance = Math.Sqrt((double)delta.X * delta.X + (double)delta.Y * delta.Y);
        if (!double.IsFinite(distance) || distance < 0.01 || distance > float.MaxValue) return;
        var ray = new RayDraw(batch, from, delta / (float)distance, (float)distance,
            Math.Min(width, 512f), Math.Min(strength, 1f), color, seed);
        if (style == RayStyle.Neutral) Neutral(ray);
        float axisWidth = Math.Min(1.25f, ray.Width * 0.12f);
        ray.Stroke(0f, 0f, ray.Length, 0f, axisWidth, color, style == RayStyle.Neutral ? 0.7f : 0.28f);
        switch (style) {
            case RayStyle.Electric: Electric(ray); break;
            case RayStyle.Fire: Fire(ray); break;
            case RayStyle.Frost: Frost(ray); break;
            case RayStyle.Poison: Poison(ray); break;
            case RayStyle.Shadow: Shadow(ray); break;
            case RayStyle.Prism: Prism(ray); break;
        }
        VfxArt.Caps(batch, from, to, color, ray.Width * 0.5f, Math.Min(strength, 1f) * 0.6f);
    }

    private static bool Finite(Vector2 point) => float.IsFinite(point.X) && float.IsFinite(point.Y);
    private static float Wave(float phase) => MathF.Sin(phase);
    private static float Wrap(float phase) => phase - MathF.Floor(phase);
    private static float Noise(int seed, int index) {
        uint value = unchecked((uint)seed + (uint)index * 747796405u + 2891336453u);
        value = ((value >> (int)((value >> 28) + 4)) ^ value) * 277803737u;
        return ((value >> 22) ^ value) / (float)uint.MaxValue;
    }
}
