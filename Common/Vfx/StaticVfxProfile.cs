using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Static profile: jagged snapping lightning polylines with forked side branches.
internal static class StaticVfxProfile
{
	public static void EmitAmbient(Projectile p, Color color, float radius, ulong tick) {
		if ((tick + (ulong)p.whoAmI) % 6 != 0) return;
		Vector2 dir = Main.rand.NextVector2Unit();
		VfxArt.SpawnDust(p.Center + dir * (radius * 0.35f), dir * 3.2f, DustID.Electric, color, 0.85f, ambient: true);
	}

	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		Vector2 screen = Main.screenPosition;
		int seed = (int)(Main.GameUpdateCount / 3) * 31 + p.whoAmI * 17;
		Vector2 prev = p.Center;
		float weight = 1f;

		for (int i = 0; i < trail.Count; i++) {
			Vector2 next = trail.Sample(i);
			Vector2 span = next - prev;
			float dist = span.Length();
			if (dist > 124f) break;
			if (dist < 2f) { weight *= 0.8f; continue; }

			Vector2 normal = new(-span.Y / dist, span.X / dist);
			float jag = HashSigned(seed + i * 13) * MathF.Min(radius * 0.42f, dist * 0.45f);
			Vector2 kink = (prev + next) * 0.5f + normal * jag;

			DrawBoltSegment(batch, prev - screen, kink - screen, color, 2.5f * weight, opacity * 0.72f * weight);
			DrawBoltSegment(batch, kink - screen, next - screen, color, 2.1f * weight, opacity * 0.65f * weight);

			if (i == 1) {
				Vector2 fork = kink + (span / dist * 0.4f + normal * MathF.Sign(jag)).SafeNormalize(normal) * (radius * 0.55f);
				DrawBoltSegment(batch, kink - screen, fork - screen, color, 1.5f, opacity * 0.52f);
			}

			prev = next;
			weight *= 0.76f;
		}

		// Snapping micro-arc hugging the projectile perimeter.
		float arcAng = HashSigned(seed + 7) * MathHelper.Pi;
		Vector2 a = p.Center - screen + arcAng.ToRotationVector2() * (radius * 0.58f);
		Vector2 b = p.Center - screen + (arcAng + 1.1f).ToRotationVector2() * (radius * 0.74f);
		Vector2 c = p.Center - screen + (arcAng + 2.2f).ToRotationVector2() * (radius * 0.52f);
		DrawBoltSegment(batch, a, b, color, 2f, opacity * 0.72f);
		DrawBoltSegment(batch, b, c, color, 1.6f, opacity * 0.6f);
	}

	public static void EmitBurstDust(Vector2 center, Color color, float radius, int count) {
		for (int i = 0; i < count; i++) {
			Vector2 dir = Main.rand.NextVector2Unit();
			VfxArt.SpawnDust(center + dir * (radius * 0.15f), dir * Main.rand.NextFloat(3.5f, 6.2f), DustID.Electric, color, 1.05f, ambient: false);
		}
	}

	public static void DrawBurst(SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		int seed = (int)(Main.GameUpdateCount / 2) * 19 + (int)radius;
		float reach = radius * (0.3f + 0.85f * (1f - fade * fade));
		for (int i = 0; i < 5; i++) {
			float ang = i * (MathHelper.TwoPi / 5f) + HashSigned(seed + i * 7) * 0.35f;
			Vector2 dir = ang.ToRotationVector2();
			Vector2 normal = new(-dir.Y, dir.X);
			Vector2 mid = pos + dir * (reach * 0.52f) + normal * (HashSigned(seed + i * 11) * reach * 0.24f);
			Vector2 tip = pos + dir * reach + normal * (HashSigned(seed + i * 23) * reach * 0.18f);
			DrawBoltSegment(batch, pos, mid, color, 2.6f * fade + 0.8f, fade * 0.9f);
			DrawBoltSegment(batch, mid, tip, color, 1.8f * fade + 0.6f, fade * 0.78f);
		}
	}

	private static void DrawBoltSegment(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float strength) {
		Vector2 span = to - from;
		float length = span.Length();
		if (strength <= 0f || length < 0.5f) return;
		float opacity = Math.Clamp(strength, 0f, 1f);
		float thickness = Math.Clamp(width * 0.55f, 1f, 2f);
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle source = new(0, 0, 1, 1);
		Color ink = new(color.R, color.G, color.B);
		float angle = span.ToRotation();
		batch.Draw(pixel, from, source, new Color(9, 17, 28) * (opacity * 0.8f), angle,
			new Vector2(0f, 0.5f), new Vector2(length, thickness + 1f), SpriteEffects.None, 0f);
		batch.Draw(pixel, from, source, ink * (opacity * 0.85f), angle,
			new Vector2(0f, 0.5f), new Vector2(length, thickness), SpriteEffects.None, 0f);
		batch.Draw(pixel, to, source, Color.Lerp(ink, Color.White, 0.65f) * opacity, 0f,
			new Vector2(0.5f), new Vector2(1.5f), SpriteEffects.None, 0f);
	}

	private static float HashSigned(int n) {
		int x = (n << 13) ^ n;
		return 1f - ((x * (x * x * 15731 + 789221) + 1376312589) & 0x7fffffff) / 1073741824f;
	}
}
