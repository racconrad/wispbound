using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// Moon shapes in Terraria's pixel size, and the burst a moon attack leaves.
internal static class MoonPixels
{
	private static readonly Color Gold = new(255, 208, 120);

	// Bright tones mostly add their light, so fading over warm walls never turns them brown.
	// Dark tones (night, the eclipse's core) stay solid: added light cannot darken.
	public static Color Lit(Color color) {
		int peak = Math.Max(color.R, Math.Max(color.G, color.B));
		return color.A == 0 || peak * 255 / color.A < 150 ? color : new Color(color.R, color.G, color.B, color.A / 3);
	}

	public static void Disc(SpriteBatch batch, Vector2 world, float radius, Color color, bool checker = false) =>
		PixelShapes.Disc(batch, world, radius, Lit(color), checker);

	public static void Ring(SpriteBatch batch, Vector2 world, float radius, Vector2 aspect, Color color) =>
		PixelShapes.Ring(batch, world, radius, aspect, Lit(color));

	public static void Line(SpriteBatch batch, Vector2 from, Vector2 to, Color color) =>
		PixelShapes.Line(batch, from, to, Lit(color));

	// An arc thick in the middle and sharp at both ends, with a soft halo around its widest layers.
	public static void Crescent(SpriteBatch batch, Vector2 world, float angle, float radius, float thickness, Color color,
		float span = 2.4f) {
		int parts = Math.Clamp((int)(radius * span / 3f), 6, 48);
		if (thickness >= 4f && Lit(color) != color)
			VfxArt.Flare(batch, world - Main.screenPosition, color, 0f, new Vector2(radius * 2.4f), 0.2f);
		for (int i = 0; i <= parts; i++) {
			float t = i / (float)parts;
			Vector2 at = world + (angle + (t - 0.5f) * span).ToRotationVector2() * radius;
			Disc(batch, at, Math.Max(2f, thickness * MathF.Sin(MathHelper.Pi * t)), color);
		}
	}

	// A four-pointed star.
	public static void Star(SpriteBatch batch, Vector2 world, float radius, Color color, float turn = 0f) {
		for (int i = 0; i < 4; i++) {
			Vector2 ray = (turn + i * MathHelper.PiOver2).ToRotationVector2();
			Line(batch, world, world + ray * radius, color);
		}
		Disc(batch, world, Math.Max(2f, radius * 0.3f), Color.White);
	}

	public static void Burst(Vector2 center, Color color, float radius) {
		if (Main.dedServ) return;
		new RingParticle(center, color, radius * 0.2f, radius, 18).Emit();
		int sparks = (int)Math.Clamp(radius / 5f, 6f, 30f);
		for (int i = 0; i < sparks; i++)
			new SparkParticle(center, Main.rand.NextVector2Circular(radius / 14f, radius / 14f), i % 3 == 0 ? Gold : color,
				1.1f, 24, 0.9f).Emit();
	}
}
