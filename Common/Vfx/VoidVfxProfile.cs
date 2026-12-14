using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Void profile: inward-collapsing dark-cored eclipse rings and converging shadow motes.
internal static class VoidVfxProfile
{
	public static void EmitAmbient(Projectile p, Color color, float radius, ulong tick) {
		if ((tick + (ulong)p.whoAmI) % 5 != 0) return;
		Vector2 offset = Main.rand.NextVector2CircularEdge(radius * 0.95f, radius * 0.95f);
		VfxArt.SpawnDust(p.Center + offset, -offset * 0.08f, DustID.Shadowflame, color, 0.95f, ambient: true);
	}

	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		Vector2 screen = Main.screenPosition;
		float spin = Main.GameUpdateCount * 0.11f + p.whoAmI;

		// Trail leaves shrinking dark-cored rings that tighten as they age.
		for (int i = trail.Count - 1; i >= 0; i -= 2) {
			Vector2 sample = trail.Sample(i);
			if (Vector2.DistanceSquared(sample, p.Center) > 128f * 128f) continue;
			float keep = 1f - (i + 1f) / (trail.Count + 1.5f);
			float r = radius * 0.52f * keep;
			Vector2 pos = sample - screen;
			VfxArt.DarkRing(batch, pos, -spin + i, r * 0.92f, opacity * 0.58f * keep);
			VfxArt.Ring(batch, pos, color, spin - i, r, opacity * 0.48f * keep);
		}

		// Dark eclipse core + inward-pulsing bright rim.
		Vector2 center = p.Center - screen;
		float pulse = 1f - (Main.GameUpdateCount % 20) / 20f;
		VfxArt.DarkRing(batch, center, -spin, radius * 0.62f, opacity * 0.72f);
		VfxArt.Ring(batch, center, color, spin, radius * (0.42f + 0.34f * pulse), opacity * 0.56f);
	}

	public static void EmitBurstDust(Vector2 center, Color color, float radius, int count) {
		for (int i = 0; i < count; i++) {
			Vector2 offset = (MathHelper.TwoPi * i / count + Main.rand.NextFloat(0.25f)).ToRotationVector2() * (radius * 0.95f);
			VfxArt.SpawnDust(center + offset, -offset * 0.11f, DustID.Shadowflame, color, 1.1f, ambient: false);
		}
	}

	public static void DrawBurst(SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		// Contracts inward to a collapse point, then snaps a tight core flash near the end.
		float collapse = 1f - progress * progress;
		float ringRadius = radius * (0.12f + 1.15f * collapse);
		VfxArt.DarkRing(batch, pos, -progress * 2.4f, ringRadius * 0.92f, fade * 0.85f);
		VfxArt.Ring(batch, pos, color, progress * 2.4f, ringRadius, fade * 0.82f);

		for (int i = 0; i < 6; i++) {
			float ang = i * (MathHelper.TwoPi / 6f) - progress * 1.6f;
			Vector2 dir = ang.ToRotationVector2();
			Vector2 outer = pos + dir * (ringRadius * 1.15f);
			Vector2 inner = pos + dir * (ringRadius * 0.55f);
			VfxArt.Line(batch, outer, inner, color, 2f * fade + 0.6f, fade * 0.68f);
		}

		if (progress > 0.55f) {
			float snap = 1f - (progress - 0.55f) / 0.45f;
			VfxArt.Ring(batch, pos, Color.White, -progress * 3f, radius * 0.28f * snap, snap * 0.75f);
		}
	}
}
