using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private readonly struct RayDraw
    {
        private readonly SpriteBatch batch;
        private readonly Vector2 from, axis, normal;
        private readonly float angle, strength;
        public readonly float Length, Width, Time;
        public readonly Color Color;
        public readonly int Seed;

        public RayDraw(SpriteBatch batch, Vector2 from, Vector2 axis, float length, float width, float strength, Color color, int seed) {
            this.batch = batch;
            this.from = from;
            this.axis = axis;
            normal = new Vector2(-axis.Y, axis.X);
            angle = MathF.Atan2(axis.Y, axis.X);
            this.strength = strength;
            Length = length;
            Width = width;
            Color = color;
            Seed = seed;
            Time = (float)(Main.GameUpdateCount % 36000) / 60f;
        }

        public int Count(float spacing, int maximum = 48) => Math.Clamp((int)Math.Min(Length / spacing, maximum), 2, maximum);
        public float Random(int index) => Noise(Seed, index);
        private Vector2 Position(float x, float y) => from + axis * x + normal * y;
        private Color Tint(Color color, float opacity) => new Color(color.R, color.G, color.B, 255) * Math.Clamp(opacity * strength, 0f, 1f);

        public void Stroke(float x1, float y1, float x2, float y2, float thickness, Color color, float opacity) {
            thickness = Math.Min(thickness, Math.Min(Width, Length) * 0.45f);
            if (thickness <= 0f || opacity <= 0f) return;
            float margin = thickness * 0.5f;
            y1 = Math.Clamp(y1, -Width * 0.5f + margin, Width * 0.5f - margin);
            y2 = Math.Clamp(y2, -Width * 0.5f + margin, Width * 0.5f - margin);
            // Butt-capped axial strokes need no inset; oblique corners do.
            float inset = y1 == y2 ? 0f : margin;
            x1 = Math.Clamp(x1, inset, Length - inset);
            x2 = Math.Clamp(x2, inset, Length - inset);
            float dx = x2 - x1, dy = y2 - y1;
            float length = MathF.Sqrt(dx * dx + dy * dy);
            if (!float.IsFinite(length) || length < 0.0001f) return;
            Color tint = Tint(color, opacity);
            if (tint.A == 0) return;
            batch.Draw(TextureAssets.MagicPixel.Value, Position(x1, y1), new Rectangle(0, 0, 1, 1), tint,
                angle + MathF.Atan2(dy, dx), new Vector2(0f, 0.5f), new Vector2(length, thickness), SpriteEffects.None, 0f);
        }

        public void Sprite(Asset<Texture2D> asset, Rectangle? source, float x, float y, float length, float height, Color color, float opacity, bool vertical = false) {
            if (!asset.IsLoaded || opacity <= 0f) return;
            length = Math.Min(length, Length);
            height = Math.Min(height, Width);
            if (length <= 0f || height <= 0f) return;
            x = Math.Clamp(x, length * 0.5f, Length - length * 0.5f);
            y = Math.Clamp(y, -Width * 0.5f + height * 0.5f, Width * 0.5f - height * 0.5f);
            Texture2D texture = asset.Value;
            int sw = source?.Width ?? texture.Width, sh = source?.Height ?? texture.Height;
            var scale = vertical ? new Vector2(height / sw, length / sh) : new Vector2(length / sw, height / sh);
            Color tint = Tint(color, opacity);
            if (tint.A == 0) return;
            batch.Draw(texture, Position(x, y), source, tint, angle + (vertical ? MathF.PI * 0.5f : 0f),
                new Vector2(sw * 0.5f, sh * 0.5f), scale, SpriteEffects.None, 0f);
        }
    }
}
