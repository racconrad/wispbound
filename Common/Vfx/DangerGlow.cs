using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx;

/// <summary>What makes an incoming attack readable in the dark: a halo on it and a mark where it lands.</summary>
internal static class DangerGlow
{
	private static float Pulse => 0.85f + 0.15f * (float)Math.Sin(Main.GameUpdateCount * 0.3f);

	public static void Halo(Vector2 world, Color color, float size) {
		Vector2 at = world - Main.screenPosition;
		VfxArt.Flare(Main.spriteBatch, at, color, 0f, new Vector2(size * Pulse), 0.75f);
		VfxArt.Flare(Main.spriteBatch, at, Color.White, 0f, new Vector2(size * 0.4f), 0.5f);
		Lighting.AddLight(world, color.ToVector3() * 0.6f);
	}

	/// <summary>A flat ring on the floor with a faint shaft over it.</summary>
	public static void Mark(Vector2 floor, Color color, float width, float height) {
		Vector2 at = floor - Main.screenPosition;
		VfxArt.SoftRing(Main.spriteBatch, at, color, width / 2f, 5f, Pulse, 0f, new Vector2(1f, 0.3f));
		VfxArt.Flare(Main.spriteBatch, at, color, 0f, new Vector2(width * 1.3f, width * 0.45f), 0.5f);
		if (height > 0f)
			VfxArt.Beam(Main.spriteBatch, at, at - new Vector2(0f, height), color, width * 0.5f, 0.2f * Pulse);
		Lighting.AddLight(floor - new Vector2(0f, 8f), color.ToVector3() * 0.5f);
	}
}
