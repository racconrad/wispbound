using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Shard profile: crisp angular rotating crystal diamonds and razor-straight fracture rays.
internal static class ShardVfxProfile
{
	public static void EmitAmbient(Projectile p, Color color, float radius, ulong tick) {
		if ((tick + (ulong)p.whoAmI) % 7 != 0) return;
		Vector2 dir = Main.rand.NextVector2Unit();
		VfxArt.SpawnDust(p.Center + dir * (radius * 0.35f), dir * 2.4f, DustID.GemAmethyst, color, 0.85f, ambient: true);
	}

	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		Vector2 screen = Main.screenPosition;
		float spin = Main.GameUpdateCount * 0.16f + p.whoAmI;
		float weight = 1f;

		// Angular diamond facets stepping behind the projectile instead of a soft smear.
		for (int i = 0; i < trail.Count; i++) {
			Vector2 sample = trail.Sample(i);
			if (Vector2.DistanceSquared(sample, p.Center) > 128f * 128f) break;
			if (i % 2 == 0) {
				float facetRad = radius * 0.46f * weight;
				float facetAngle = spin * (i % 4 == 0 ? 1f : -1f) + i * 0.7f;
				VfxArt.Mote(batch, sample - screen, color, facetAngle, facetRad, 1.7f, opacity * 0.52f * weight);
			}
			weight *= 0.78f;
		}

		Vector2 center = p.Center - screen;
		VfxArt.Mote(batch, center, color, spin, radius * 0.76f, 2.1f, opacity * 0.72f);
		Vector2 glintDir = (spin * -0.5f).ToRotationVector2() * (radius * 0.95f);
		VfxArt.Line(batch, center - glintDir, center + glintDir, Color.White, 1.5f, opacity * 0.55f);
	}

	public static void EmitBurstDust(Vector2 center, Color color, float radius, int count) {
		for (int i = 0; i < count; i++) {
			Vector2 dir = (MathHelper.TwoPi * i / count).ToRotationVector2();
			VfxArt.SpawnDust(center, dir * Main.rand.NextFloat(3.4f, 5.6f), DustID.GemAmethyst, color, 1f, ambient: false);
		}
	}

	public static void DrawBurst(SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		float ease = 1f - fade * fade;
		VfxArt.Mote(batch, pos, color, progress * 1.8f, radius * (0.28f + 0.85f * ease), 2.4f, fade * 0.78f);
		for (int i = 0; i < 7; i++) {
			float ang = i * (MathHelper.TwoPi / 7f) + 0.2f;
			Vector2 dir = ang.ToRotationVector2();
			Vector2 inner = pos + dir * (radius * (0.12f + 0.55f * ease));
			Vector2 outer = pos + dir * (radius * (0.35f + 0.95f * ease));
			VfxArt.Line(batch, inner, outer, color, 2.4f * fade + 0.8f, fade * 0.85f);
			VfxArt.Line(batch, inner, outer, Color.White, 1f, fade * 0.55f);
		}
	}
}
