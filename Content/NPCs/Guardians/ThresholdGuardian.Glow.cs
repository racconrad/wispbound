using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// Her light is one soft glow. The three guardians' colours sit inside it and drift round her,
// and when she casts they flow into her hands.
public partial class ThresholdGuardian
{
	// 0 while she hovers, 1 as the cast leaves her hands.
	private float Gather => IsFighting && NPC.ai[1] >= CastAt - WindupTicks
		? MathHelper.Clamp((NPC.ai[1] - (CastAt - WindupTicks)) / WindupTicks, 0f, 1f) : 0f;

	private float Spent => Releasing ? 1f - NPC.ai[1] / ReleaseTicks : 0f;

	private static Color ElementColor(int attack) => ElementOf(attack) == GuardianElement.Holy ? Gold : ElementOf(attack).Mid;

	private static GuardianElement ElementOf(int attack) => attack switch {
		Leaves => GuardianElement.Forest,
		SteamBubbles => GuardianElement.Ocean,
		Embers => GuardianElement.Desert,
		_ => GuardianElement.Holy
	};

	private void DrawGlow(SpriteBatch batch, Vector2 center, Vector2 screenPos, float fade) {
		float time = Main.GlobalTimeWrappedHourly, power = 1f + 0.2f * (Phase - 1), gather = Gather;
		float pulse = 0.92f + 0.08f * MathF.Sin(time * 2.2f);
		VfxTextures.Bloom(batch, center, Gold, 190f * pulse * power, 0.3f * fade);
		VfxTextures.Bloom(batch, center, Pale, 95f * pulse, 0.38f * fade);
		// Slow beams turning behind her, so the light is never still.
		for (int i = 0; i < 5; i++)
			VfxTextures.Lance(batch, center, i % 2 == 0 ? Gold : Pale, time * 0.25f + i * MathHelper.Pi / 5f,
				new Vector2(360f * power, 30f), 0.17f * fade * (0.7f + 0.3f * MathF.Sin(time * 2f + i)));
		for (int i = 0; i < 4; i++) {
			GuardianElement element = Shells[i].Element;
			// The charge winds the colours round her faster and faster.
			float angle = time * (0.7f + 0.15f * i) + i * MathHelper.PiOver2 + gather * gather * 22f;
			float reach = (55f + 16f * MathF.Sin(time * 1.3f + i * 2f)) * power;
			Vector2 at = center + new Vector2(MathF.Cos(angle) * reach, MathF.Sin(angle) * reach * 0.7f);
			at = Vector2.Lerp(at, Hand(i % 2) - screenPos, MathF.Pow(gather, 6f));
			VfxTextures.Bloom(batch, at, element.Mid, 100f * pulse * (1f + 0.4f * gather), 0.4f * fade);
			VfxTextures.Bloom(batch, at, element.Light, 38f * pulse, 0.32f * fade);
		}
		for (int i = 0; i < 8 && gather > 0f; i++) {
			Vector2 at = center + (gather * gather * 22f + i * MathHelper.PiOver4).ToRotationVector2() * (96f - 40f * gather);
			VfxTextures.Bloom(batch, at, ElementColor((int)NPC.ai[2]), 18f, 0.8f * gather * fade);
			VfxTextures.Bloom(batch, at, Pale, 7f, gather * fade);
		}
		if (gather <= 0f && Spent <= 0f) return;
		Color color = ElementColor(gather > 0f ? (int)NPC.ai[2] : LastCast);
		float k = Math.Max(gather * gather, Spent);
		for (int side = 0; side < 2; side++) {
			Vector2 hand = Hand(side) - screenPos;
			VfxTextures.Bloom(batch, hand, color, 14f + 52f * k, 0.8f * k);
			VfxTextures.Bloom(batch, hand, Pale, 6f + 20f * k, k);
			VfxArt.Flare(batch, hand, Pale, time * 3f + side, new Vector2(30f + 90f * k, 10f + 8f * k), 0.8f * k);
			VfxArt.Flare(batch, hand, color, time * 3f + side + MathHelper.PiOver2, new Vector2(20f + 60f * k, 8f), 0.6f * k);
		}
	}

	private void Shine() {
		if (Main.dedServ) return;
		Lighting.AddLight(NPC.Center, 1.4f, 1.2f, 0.8f);
		if (!VfxArt.Visible(NPC.Center, 300f)) return;
		if (Main.rand.NextBool(2))
			new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(100f, 100f), -Vector2.UnitY * 0.6f,
				GuardianElement.Holy.Light, 0.55f, 34).Emit();
		// Now and then a mote of one element comes loose from the glow and drifts off.
		if (Main.GameUpdateCount % 9 == 0) {
			GuardianElement element = Shells[Main.rand.Next(3)].Element;
			new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(90f, 70f),
				new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.4f, 1.2f)), element.Light, 0.6f, 55, 0.98f).Emit();
		}
		float gather = Gather;
		if (gather <= 0f) return;
		Color color = ElementColor((int)NPC.ai[2]);
		for (int side = 0; side < 2; side++) {
			Vector2 hand = Hand(side);
			for (int i = 0; i < 2; i++) {
				Vector2 from = hand + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(60f, 140f);
				new RoundGlowParticle(from, (hand - from) / 14f, i == 0 ? color : Pale, 0.65f, 14, 1f).Emit();
			}
		}
	}

	// The cast leaves her hands: a flash, a ring and sparks flung outward.
	private void ReleaseBurst() {
		Color color = ElementColor(LastCast);
		for (int side = 0; side < 2; side++) {
			Vector2 hand = Hand(side);
			new RingParticle(hand, color, 6f, 80f, 20).Emit();
			new RingParticle(hand, Pale, 4f, 46f, 14).Emit();
			for (int i = 0; i < 10; i++)
				new SparkParticle(hand, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(4f, 11f), i % 2 == 0 ? color : Pale, 1.1f, 24).Emit();
		}
	}
}
