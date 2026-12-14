using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// One generic effect per stage of an action. Warning lines, beams, impacts and boss moments already live in
// WarnLine, RayVfx, ImpactVfx and VfxShake.
internal static class PartVfx
{
	// Power builds up: pieces of the element fall into the caster. Call every tick of the wind-up with progress 0..1.
	public static void Charge(Vector2 center, VfxStyle style, Color color, float progress, float radius = 70f) {
		if (Main.dedServ || Main.GameUpdateCount % 3 != 0) return;
		for (int i = 0; i <= (int)(progress * 2f); i++) {
			Vector2 offset = Main.rand.NextVector2Unit() * radius;
			Piece(style, center + offset, -offset / 11f, color, 0.5f + progress * 0.4f, 18);
		}
		new RoundGlowParticle(center, Vector2.Zero, color, 0.4f + progress, 8).Emit();
	}

	// The attack leaves: a fan of pieces along the aim and a small ring at the origin.
	public static void Cast(Vector2 origin, Vector2 aim, VfxStyle style, Color color, float power = 1f) {
		if (Main.dedServ) return;
		Vector2 forward = aim.SafeNormalize(Vector2.UnitX);
		new RingParticle(origin, color, 4f, 26f * power, 12).Emit();
		for (int i = 0; i < 7; i++)
			Piece(style, origin, forward.RotatedByRandom(0.45f) * Main.rand.NextFloat(3f, 7f), color, 0.7f * power, 18);
	}

	// This circle is about to hurt. Draw every tick in screen coordinates: the inner ring meets the edge on impact.
	public static void WarnArea(SpriteBatch batch, Vector2 center, float radius, Color color, float progress) {
		VfxArt.SoftRing(batch, center, color, radius, 5f, 0.4f + 0.6f * progress, 0f, Vector2.One);
		VfxArt.SoftRing(batch, center, Color.White, radius * progress, 3f, 0.8f * progress, 0f, Vector2.One);
	}

	// Good for the player (heal, buff): light only rises, so it never reads as an attack.
	public static void Boon(Rectangle body, Color color) {
		for (int i = 0; i < 10; i++)
			new RoundGlowParticle(Main.rand.NextVector2FromRectangle(body), new Vector2(0f, -Main.rand.NextFloat(1f, 2.5f)), color, 0.45f, 36).Emit();
	}

	public static void Appear(Vector2 center, VfxStyle style, Color color, float size = 1f) {
		if (Main.dedServ) return;
		for (int i = 0; i < 12; i++) {
			Vector2 offset = (i * MathHelper.TwoPi / 12f).ToRotationVector2() * 46f * size;
			Piece(style, center + offset, -offset / 11f, color, 0.8f * size, 20);
		}
		new RoundGlowParticle(center, Vector2.Zero, color, 1.4f * size, 20).Emit();
	}

	public static void Vanish(Vector2 center, VfxStyle style, Color color, float size = 1f) {
		if (Main.dedServ) return;
		for (int i = 0; i < 14; i++)
			Piece(style, center, Main.rand.NextVector2Circular(5f, 5f) * size, color, 0.8f * size, 26);
		new SmokeParticle(center, new Vector2(0f, -0.4f), color * 0.6f, 0.5f * size, 1.4f * size, 34).Emit();
	}

	// Each element has its own shape, so it can be told apart without relying on colour.
	private static void Piece(VfxStyle style, Vector2 at, Vector2 velocity, Color color, float scale, int life) {
		WispParticle piece = style switch {
			VfxStyle.Haunt => new RibbonParticle(at, velocity, color, 7f * scale, life),
			VfxStyle.Spore => new SmokeParticle(at, velocity, color, 0.3f * scale, 0.9f * scale, life),
			VfxStyle.Shard => new ShardParticle(at, velocity, color, scale, life, gravity: 0f),
			VfxStyle.Static => new SparkParticle(at, velocity, color, scale, life),
			VfxStyle.Void => new SmokeParticle(at, velocity, Color.Lerp(color, Color.Black, 0.6f), 0.8f * scale, 0.2f * scale, life, gravity: 0f),
			_ => new RoundGlowParticle(at, velocity, color, 0.6f * scale, life),
		};
		piece.Emit();
	}
}
