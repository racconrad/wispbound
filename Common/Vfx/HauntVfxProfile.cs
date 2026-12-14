using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Haunt profile: wavering spectral ribbon, swaying vertical wisp flame, and rising ghost motes.
internal static class HauntVfxProfile
{
	public static void EmitAmbient(Projectile p, Color color, float radius, ulong tick) {
		if ((tick + (ulong)p.whoAmI) % 6 != 0) return;
		float sway = MathF.Sin((tick + (ulong)p.whoAmI) * 0.2f) * 0.8f;
		Vector2 offset = new(Main.rand.NextFloat(-radius * 0.35f, radius * 0.35f), Main.rand.NextFloat(-radius * 0.2f, radius * 0.2f));
		VfxArt.SpawnDust(p.Center + offset, new Vector2(sway, -1.5f), DustID.DungeonSpirit, color, 0.9f, ambient: true);
	}

	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		Vector2 screen = Main.screenPosition;
		float phase = Main.GameUpdateCount * 0.22f + p.whoAmI * 0.7f;
		Vector2 prev = p.Center;
		float weight = 1f;

		for (int i = 0; i < trail.Count; i++) {
			Vector2 raw = trail.Sample(i);
			Vector2 step = raw - prev;
			float dist = step.Length();
			if (dist > 120f) break;
			if (dist < 1.5f) { weight *= 0.82f; continue; }

			Vector2 normal = new(-step.Y / dist, step.X / dist);
			float wave = MathF.Sin(phase + i * 1.15f) * radius * 0.28f * (i + 1) * 0.25f;
			Vector2 swayed = raw + normal * wave;
			Vector2 seg = swayed - prev;
			float segLen = seg.Length();
			VfxArt.Flare(batch, (prev + swayed) * 0.5f - screen, color, seg.ToRotation(),
				new Vector2(segLen * 1.9f + radius * 0.5f * weight, radius * 0.42f * weight), opacity * 0.46f * weight);

			if (i == 1 || i == 3)
				VfxArt.Flare(batch, swayed - screen - new Vector2(0f, i * 2.2f), color, -MathHelper.PiOver2,
					new Vector2(radius * 0.55f * weight, radius * 0.26f * weight), opacity * 0.5f * weight);

			prev = swayed;
			weight *= 0.78f;
		}

		// Tall, gently swaying wisp aura (reads vertically rather than a cross).
		float lean = MathF.Sin(phase * 0.7f) * 0.22f;
		Vector2 pos = p.Center - screen;
		VfxArt.Flare(batch, pos - new Vector2(0f, radius * 0.14f), color, -MathHelper.PiOver2 + lean,
			new Vector2(radius * 1.6f, radius * 0.72f), opacity * 0.45f);
	}

	public static void EmitBurstDust(Vector2 center, Color color, float radius, int count) {
		for (int i = 0; i < count; i++) {
			float angle = MathHelper.TwoPi * i / count + Main.rand.NextFloat(0.4f);
			Vector2 vel = new(MathF.Cos(angle) * 1.6f, -Main.rand.NextFloat(1.6f, 3.8f));
			VfxArt.SpawnDust(center + angle.ToRotationVector2() * (radius * 0.25f), vel, DustID.DungeonSpirit, color, 1.05f, ambient: false);
		}
	}

	public static void DrawBurst(SpriteBatch batch, Vector2 pos, Color color, float radius, float progress, float fade) {
		float ease = 1f - fade * fade;
		VfxArt.Ring(batch, pos - new Vector2(0f, progress * radius * 0.35f), color, progress * 0.8f, radius * (0.25f + 0.75f * ease), fade * 0.45f);
		for (int i = 0; i < 6; i++) {
			float ang = i * (MathHelper.TwoPi / 6f) + progress * 1.4f;
			float driftX = MathF.Cos(ang) * radius * (0.18f + 0.65f * ease);
			float riseY = -radius * (0.2f + 1.15f * progress) * (0.7f + i % 3 * 0.2f);
			Vector2 wispPos = pos + new Vector2(driftX, riseY);
			VfxArt.Flare(batch, wispPos, color, -MathHelper.PiOver2 + MathF.Sin(ang) * 0.25f,
				new Vector2(radius * 0.75f * fade, radius * 0.3f * fade), fade * 0.65f);
		}
	}
}
