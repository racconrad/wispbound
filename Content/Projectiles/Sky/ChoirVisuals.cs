using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Sky;

// The attack sprites (Content/Projectiles/Sky/Art): 4-frame vertical strips drawn with
// normal blending; their own outline keeps them readable on the bright sky, so there is no tint or rim.
internal static class ChoirVisuals
{
    public const int Frames = 4, FrameTicks = 6;

    public static void Sprite(SpriteBatch batch, string name, Vector2 p, float rotation, float alpha = 1f) {
        Texture2D texture = ModContent.Request<Texture2D>("Wispbound/Content/Projectiles/Sky/Art/" + name).Value;
        int height = texture.Height / Frames;
        // Each copy starts at its own frame, so a ring of them does not flicker in step.
        int frame = (int)((Main.GameUpdateCount / FrameTicks + (uint)(p.X * 0.13f + p.Y * 0.07f)) % Frames);
        Rectangle source = new(0, frame * height, texture.Width, height);
        Vector2 at = new(MathF.Round(p.X / 2f) * 2f, MathF.Round(p.Y / 2f) * 2f);
        batch.Draw(texture, at, source, Color.White * alpha, rotation, source.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
    }

    // Both the sun feather and the moon comet are drawn pointing right; they turn toward the flight.
    public static void Feather(SpriteBatch batch, Vector2 p, Vector2 direction, bool solar, float age) {
        float sway = solar ? 0f : MathF.Sin(age * 0.12f) * 0.1f;
        float rotation = direction.ToRotation() + sway;
        Sprite(batch, solar ? "AlkonostFeather" : "SirinComet", p, rotation);
    }

    // One crest of a travelling wave: a crescent bulging toward the direction of travel (the art bulges to the right).
    public static void Crest(SpriteBatch batch, Vector2 p, Vector2 direction, bool solar, float alpha) =>
        Sprite(batch, solar ? "AlkonostCrest" : "SirinCrest", p, direction.ToRotation(), alpha);
}
