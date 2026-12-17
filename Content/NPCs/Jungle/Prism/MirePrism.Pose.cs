using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Jungle.Prism;

// Client-side body language: every offset is whole pixels of motion or a rotation, never a scaled sprite.
public partial class MirePrism
{
	private static readonly Color[] Tints = [new(120, 255, 90), new(60, 230, 210), new(255, 70, 200), new(255, 190, 60), new(90, 140, 255), new(235, 235, 255), Color.White];
	// Where each arm rests around the body, in degrees (screen down is positive).
	private static readonly float[] Slots = [-140f, -40f, 5f, 175f, 130f, 50f];

	private readonly float[] pose = new float[6], reach = new float[6];
	private float release, heat;
	private int seenArm = -1, seenStart = -1, releasedArm = -1, bladeOut;
	private Vector2 kick, lean;

	// The player's spot when the sword locked it, else wherever the player is now.
	private Vector2 Aim => locked ? mark : Target.Center;
	private float WindFrac => Winding >= 0 && stepLen > 0 ? MathHelper.Clamp((Timer - stepStart) / stepLen, 0f, 1f) : 0f;
	private bool Armed(int arm) => Winding == arm || Winding == All;
	private float Grow(int arm) => State == Act.Shatter && arm >= ArmsAt[Phase] ? Timer / ShatterTicks : 1f;
	private Vector2 Body => NPC.Center + lean;

	private Vector2 Hand(int arm) {
		float angle = Utils.AngleLerp(MathHelper.ToRadians(Slots[arm]) + NPC.rotation, (Aim - Body).ToRotation(), pose[arm]);
		return Body + angle.ToRotationVector2() * reach[arm] * Grow(arm);
	}

	private void Animate() {
		if (Main.dedServ) return;
		Vector2 dir = (Aim - NPC.Center).SafeNormalize(Vector2.UnitY);
		if (Winding != seenArm || stepStart != seenStart) {
			if (seenArm >= 0 && State == Act.Wind) Release(seenArm, dir);
			(seenArm, seenStart) = (Winding, stepStart);
		}
		release = release < 0.02f ? 0f : release * 0.88f;
		bladeOut = Math.Max(0, bladeOut - 1);
		// Pulls back while the arm charges, snaps forward on release.
		lean = dir * (-8f * WindFrac * WindFrac) + kick * 14f * release;
		heat += ((State == Act.Heat ? 1f : 0f) - heat) * 0.08f;
		NPC.rotation = Utils.AngleLerp(NPC.rotation, State == Act.Heat ? (Target.Center - NPC.Center).ToRotation() + MathHelper.PiOver2 : 0f, 0.03f);
		for (int i = 0; i < 6; i++) {
			pose[i] += ((Armed(i) ? 1f : 0f) - pose[i]) * 0.15f;
			float boost = releasedArm == i || releasedArm == All ? release * 70f : 0f;
			float want = 120f - 20f * pose[i] * WindFrac + boost + MathF.Sin(Main.GameUpdateCount * 0.05f + i) * 6f;
			reach[i] += (want - reach[i]) * 0.3f;
			if (!Armed(i) || WindFrac <= 0f || Timer % 2 != 0) continue;
			Vector2 hand = Hand(i), from = hand + Main.rand.NextVector2Unit() * (46f - 30f * WindFrac);
			VfxArt.SpawnDust(from, (hand - from) * 0.1f, DustID.TintableDustLighted, Tints[i], 1f + 0.6f * WindFrac, false);
		}
		if (State == Act.Heat && Timer % 2 == 0)
			VfxArt.SpawnDust(NPC.Center + Main.rand.NextVector2Circular(60f, 60f), new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(1f, 2.5f)), DustID.Smoke, Color.White, 1.4f, false);
	}

	private void Release(int arm, Vector2 dir) {
		(release, releasedArm, kick) = (1f, arm, dir);
		if (arm == (int)Arm.Sword) bladeOut = 90;
		SoundEngine.PlaySound(arm switch {
			(int)Arm.Sword => SoundID.Item71, (int)Arm.Censer => SoundID.Item9, (int)Arm.Rod => SoundID.Item8,
			(int)Arm.Gauntlet => SoundID.Item69, (int)Arm.Chalice => SoundID.Item85, (int)Arm.Bell => SoundID.Item35, _ => SoundID.Item74,
		}, NPC.Center);
		Kit.VfxShake.At(NPC.Center, 2f, 0.15f, 1600f);
		for (int i = 0; i < 6; i++)
			if (arm == All || arm == i) VfxArt.DustBurst(Hand(i), Tints[i], 10, 24f, 6f, 1.3f);
	}
}
