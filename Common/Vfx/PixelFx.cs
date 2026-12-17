using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Weapon effects in the game's own pixels: sprites at scale 1, 2x2 blocks on the screen's even grid and glowing dust.
// Drop-in for WeaponFx (same Trail/Pop/Gather/Rise signatures), without its soft particles.
internal static class PixelFx
{
	private const int Dust = DustID.TintableDustLighted;

	// A rectangle of w x h blocks (2 px each) centred on `at`, snapped so no block lands between pixels.
	public static void Rect(SpriteBatch sb, Vector2 at, int w, int h, Color color) {
		Vector2 size = new(w * 2f, h * 2f), corner = at - size / 2f;
		corner = new Vector2(MathF.Round(corner.X / 2f) * 2f, MathF.Round(corner.Y / 2f) * 2f);
		sb.Draw(TextureAssets.MagicPixel.Value, corner, null, color, 0f, Vector2.Zero, size, SpriteEffects.None, 0f);
	}

	public static Vector2 Snap(Vector2 at) => new(MathF.Round(at.X / 2f) * 2f, MathF.Round(at.Y / 2f) * 2f);

	public static void Block(SpriteBatch sb, Vector2 at, Color color, int cells = 1) => Rect(sb, at, cells, cells, color);

	// A chain of blocks alternating a and b; `sag` bows it downward and `nub` hangs a small leaf off every fifth block.
	public static void Line(SpriteBatch sb, Vector2 from, Vector2 to, Color a, Color b, int cells = 1, float sag = 0f, Color? nub = null) {
		Vector2 span = to - from;
		float step = cells * 2f;
		int count = (int)(span.Length() / step);
		if (count < 1) return;
		Vector2 side = new Vector2(-span.Y, span.X).SafeNormalize(Vector2.Zero);
		for (int i = 0; i <= count; i++) {
			float t = i / (float)count;
			Vector2 at = from + span * t + new Vector2(0f, MathF.Sin(t * MathHelper.Pi) * sag);
			Block(sb, at, i % 2 == 0 ? a : b, cells);
			if (nub != null && i % 5 == 2) Block(sb, at + side * (i % 10 == 2 ? -5f : 5f), nub.Value, 1);
		}
	}

	// A small pixel glyph: every '#' is one block, `at` is its centre.
	public static void Glyph(SpriteBatch sb, Vector2 at, string[] rows, Color color) {
		for (int y = 0; y < rows.Length; y++)
			for (int x = 0; x < rows[y].Length; x++)
				if (rows[y][x] == '#') Block(sb, at + new Vector2((x - rows[y].Length / 2f + 0.5f) * 2f, (y - rows.Length / 2f + 0.5f) * 2f), color);
	}

	// A sheet of paper that turns over as it flutters: its width runs from two blocks to six.
	public static void Page(SpriteBatch sb, Vector2 at, float phase, Color paper, Color ink) {
		int w = 2 + 2 * (int)(MathF.Abs(MathF.Cos(phase)) * 2.99f);
		at = Snap(at);
		Rect(sb, at, w, 6, paper);
		if (w < 4) return;
		for (int y = -4; y <= 4; y += 4) Rect(sb, at + new Vector2(0f, y), w - 2, 1, ink);
	}

	public static Texture2D Proj(int id) {
		Main.instance.LoadProjectile(id);
		return TextureAssets.Projectile[id].Value;
	}

	public static Rectangle ProjFrame(int id, Texture2D tex, int frame) {
		int frames = Math.Max(1, Main.projFrames[id]);
		return tex.Frame(1, frames, 0, Math.Abs(frame) % frames);
	}

	// Fading copies of the sprite where the projectile just was. Needs TrailCacheLength and TrailingMode 0.
	public static void Ghosts(Projectile p, Texture2D tex, Rectangle? frame, Color color, float strength = 0.5f) {
		Vector2 origin = (frame?.Size() ?? tex.Size()) / 2f;
		SpriteEffects flip = p.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		int n = p.oldPos.Length;
		for (int i = n - 1; i >= 1; i--) {
			if (p.oldPos[i] == Vector2.Zero) continue;
			Main.EntitySpriteDraw(tex, p.oldPos[i] + p.Size / 2f - Main.screenPosition, frame, color * (strength * (1f - i / (float)n)),
				p.oldRot[i], origin, 1f, flip);
		}
	}

	// A vanilla bolt sprite at scale 1 with fading copies behind it; the caller keeps Projectile.rotation along the flight.
	public static void Bolt(Projectile p, int id, Color glow) {
		Texture2D tex = Proj(id);
		Rectangle frame = ProjFrame(id, tex, 0);
		Ghosts(p, tex, frame, glow);
		Underglow(Main.spriteBatch, p.Center - Main.screenPosition, glow, 8f, 0.4f);
		Main.EntitySpriteDraw(tex, p.Center - Main.screenPosition, frame, Color.White, p.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
	}

	// A faint soft glow under a real sprite.
	public static void Underglow(SpriteBatch sb, Vector2 screen, Color color, float radius, float strength = 0.5f) =>
		VfxTextures.Bloom(sb, screen, color, radius, strength);

	public static void Spark(Vector2 at, Color color, float scale = 1f, Vector2 velocity = default) =>
		VfxArt.SpawnDust(at, velocity, Dust, color, scale, false);

	public static void Trail(Projectile p, Color color, float size = 1f) {
		if (Main.GameUpdateCount % 2 == 0) Spark(p.Center + Main.rand.NextVector2Circular(3f, 3f), color, 0.8f * size, -p.velocity * 0.05f);
	}

	public static void Pop(Vector2 at, Color color, float size = 1f, int sparks = 8) {
		VfxArt.DustBurst(at, color, sparks + 4, 8f * size, 4.5f * size, 1f);
		Ring(at, color, 16f * size, 8);
	}

	public static void Gather(Vector2 at, Color color, float radius, int count = 2) {
		for (int i = 0; i < count; i++) {
			Vector2 from = Main.rand.NextVector2CircularEdge(radius, radius);
			Spark(at + from, color, 0.9f, -from * 0.07f);
		}
	}

	public static void Rise(Vector2 at, Color color, int count = 6, float spread = 14f) {
		for (int i = 0; i < count; i++)
			Spark(at + Main.rand.NextVector2Circular(spread, spread), color, 0.9f, new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(1f, 2.5f)));
	}

	// Dust spaced round a circle; `drift` pushes it out (or in) as it fades.
	public static void Ring(Vector2 at, Color color, float radius, int count, float drift = 0f, float scale = 1f, float turn = 0f) {
		for (int i = 0; i < count; i++) {
			Vector2 dir = (turn + i * MathHelper.TwoPi / count).ToRotationVector2();
			Spark(at + dir * radius, color, scale, dir * drift);
		}
	}

	// Dust every few pixels from one point to another, for a flash along a chain or a bolt.
	public static void DustLine(Vector2 from, Vector2 to, Color color, float step = 8f, float scale = 1f, float jitter = 0f) {
		Vector2 span = to - from;
		int count = (int)(span.Length() / step);
		for (int i = 0; i <= count; i++)
			Spark(from + span * (i / (float)Math.Max(1, count)) + Main.rand.NextVector2Circular(jitter, jitter), color, scale);
	}
}
