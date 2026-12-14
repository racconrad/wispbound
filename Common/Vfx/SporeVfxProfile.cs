using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Spore profile: billowing round puffs that swell and sag downward, plus slow falling spores.
internal static class SporeVfxProfile
{
	public static void EmitAmbient(Projectile p, Color color, float radius, ulong tick) {
		if ((tick + (ulong)p.whoAmI) % 5 != 0) return;
		Vector2 pos = p.Center + Main.rand.NextVector2Circular(radius * 0.45f, radius * 0.45f);
		Vector2 vel = new(Main.rand.NextFloat(-0.65f, 0.65f), Main.rand.NextFloat(0.45f, 1.15f));
		VfxArt.SpawnDust(pos, vel, DustID.JungleSpore, color, 0.95f, ambient: true);
	}

	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		Vector2 screen = Main.screenPosition;
		float pulse = 0.9f + 0.14f * MathF.Sin(Main.GameUpdateCount * 0.15f + p.whoAmI);

		// Soft round puffs that expand and droop slightly with age along the trail.
		for (int i = trail.Count - 1; i >= 0; i--) {
			Vector2 sample = trail.Sample(i);
			if (Vector2.DistanceSquared(sample, p.Center) > 132f * 132f) continue;
			float ageFrac = (i + 1f) / (trail.Count + 1f);
			float fade = (1f - ageFrac) * opacity;
			float puffRadius = radius * (0.34f + 0.32f * ageFrac);
			Vector2 sag = new(MathF.Sin(i * 2.4f + p.whoAmI) * radius * 0.14f, ageFrac * radius * 0.28f);
			Vector2 pos = sample + sag - screen;
			VfxArt.Ring(batch, pos, color, i * 0.9f, puffRadius, fade * 0.34f);
			VfxArt.Flare(batch, pos, color, i * 0.6f, new Vector2(puffRadius * 1.45f), fade * 0.28f);
		}

		Vector2 center = p.Center - screen;
		VfxArt.Ring(batch, center, color, Main.GameUpdateCount * 0.04f, radius * 0.56f * pulse, opacity * 0.4f);
		for (int k = 0; k < 2; k++) {
			float orb = Main.GameUpdateCount * 0.09f + p.whoAmI + k * MathHelper.Pi;
			Vector2 speck = center + orb.ToRotationVector2() * (radius * 0.62f);
			VfxArt.Flare(batch, speck, color, 0f, new Vector2(radius * 0.36f), opacity * 0.48f);
		}
	}

	public static void EmitBurstDust(Vector2 center, Color color, float radius, int count) {
		for (int i = 0; i < count; i++) {
			Vector2 dir = (MathHelper.TwoPi * i / count + Main.rand.NextFloat(0.3f)).ToRotationVector2();
			Vector2 vel = dir * Main.rand.NextFloat(1.2f, 2.8f) + new Vector2(0f, 0.7f);
			VfxArt.SpawnDust(center + dir * (radius * 0.2f), vel, DustID.JungleSpore, color, 1.1f, ambient: false);
		}
	}

	public static void DrawBurst(SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		float bloom = 1f - fade * fade;
		for (int i = 0; i < 6; i++) {
			float ang = i * (MathHelper.TwoPi / 6f) + 0.35f;
			Vector2 offset = ang.ToRotationVector2() * (radius * (0.18f + 0.68f * bloom));
			offset.Y += progress * radius * 0.32f;
			float puff = radius * (0.28f + 0.36f * bloom);
			VfxArt.Ring(batch, pos + offset, color, ang, puff, fade * 0.42f);
			VfxArt.Flare(batch, pos + offset, color, ang, new Vector2(puff * 1.35f), fade * 0.25f);
		}
	}
}
