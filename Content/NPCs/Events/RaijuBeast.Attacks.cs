using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Events;

public partial class RaijuBeast
{
	private void PrepareFork(Player target) {
		NPC.velocity = Vector2.Zero;
		if (Timer == 0)
			BossAudio.Play(BossAudio.RaijuGrowl, NPC.Center);
		if (Timer == 1 && Server) {
			float side = NPC.Center.X < target.Center.X ? -1f : 1f;
			forkPoints = SecondPhase ? (byte)5 : (byte)4;
			fork[0] = NPC.Center;
			fork[1] = target.Center + new Vector2(side * 130f, -190f);
			fork[2] = target.Center;
			fork[3] = target.Center + new Vector2(-side * 240f, -155f);
			fork[4] = target.Center + new Vector2(side * 220f, -60f);
			NPC.netUpdate = true;
		}
		PartVfx.Charge(NPC.Center, VfxStyle.Static, BossColors.Storm, Timer / 40f);
		if (Timer >= 40)
			Enter(Ride);
	}

	private void RideFork() {
		if (Timer == 0) {
			BossAudio.Play(BossAudio.RaijuDischarge, NPC.Center);
			PartVfx.Cast(NPC.Center, fork[1] - fork[0], VfxStyle.Static, BossColors.Storm, 1.5f);
			VfxShake.Cue(NPC.Center);
		}
		int legs = Math.Max(1, forkPoints - 1);
		int leg = Math.Min(Timer / LegTicks, legs - 1);
		Vector2 next = Vector2.Lerp(fork[leg], fork[leg + 1], (Timer - leg * LegTicks + 1) / (float)LegTicks);
		Face(next.X);
		NPC.velocity = Vector2.Zero;
		NPC.Center = next;
		if (!Main.dedServ)
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Main.rand.NextVector2Circular(2f, 2f),
				DustID.TintableDustLighted, BossColors.Storm, 1f, noGravity: false);
		if (Timer >= LegTicks * legs - 1) {
			// Phase 2 leaves crackling aftershock wires along every ridden lightning segment.
			if (SecondPhase) {
				int wire = ModContent.ProjectileType<SparkAftershock>();
				for (int i = 0; i < legs; i++)
					Fire(wire, fork[i], Vector2.Zero, 15, fork[i + 1].X, fork[i + 1].Y);
			}
			Enter(Pant);
		}
	}

	private void CastThunderBalls(Player target) {
		NPC.velocity *= 0.8f;
		Face(target.Center.X);
		if (Timer == 0)
			BossAudio.Play(BossAudio.RaijuGrowl with { Pitch = -0.1f }, NPC.Center);
		if (Timer < 38) {
			PartVfx.Charge(NPC.Center, VfxStyle.Static, BossColors.Storm, Timer / 38f);
			return;
		}
		if (Timer == 38) {
			BossAudio.Play(BossAudio.RaijuDischarge with { Pitch = 0.15f }, NPC.Center);
			int type = ModContent.ProjectileType<ThunderBall>();
			float speed = SecondPhase ? 6.6f : 5.6f;
			float[] angles = SecondPhase ? [0.6f, MathHelper.Pi - 0.6f, -0.75f] : [0.78f, MathHelper.Pi - 0.78f];
			foreach (float angle in angles) {
				Fire(type, NPC.Center, angle.ToRotationVector2() * speed, 14);
				PartVfx.Cast(NPC.Center, angle.ToRotationVector2(), VfxStyle.Static, BossColors.Storm);
			}
		}
		if (Timer >= 72)
			Enter(Pant);
	}

	private void RunDive(Player target) {
		NPC.velocity = new Vector2(0f, 13f);
		NPC.noTileCollide = NPC.Bottom.Y < target.Bottom.Y - 32f;
		if ((Timer > 1 && NPC.collideY && !NPC.noTileCollide) || Timer >= 70)
			Enter(Crackle);
	}

	private void ChargeDischarge() {
		NPC.velocity = Vector2.Zero;
		if (Timer == 0) {
			Fire(ModContent.ProjectileType<EventHazard>(), NPC.Bottom, Vector2.Zero, 15, 60f);
			if (SecondPhase) {
				int ball = ModContent.ProjectileType<ThunderBall>();
				Fire(ball, NPC.Center, new Vector2(-5.5f, -4.5f), 14);
				Fire(ball, NPC.Center, new Vector2(5.5f, -4.5f), 14);
			}
		}
		if (Timer % 20 == 0 && !Main.dedServ) {
			BossAudio.Play(BossAudio.RaijuSnap with { Pitch = Timer / 80f }, NPC.Center);
			float reach = 160f * (1 + Timer / 20);
			for (int i = 0; i < 30; i++)
				VfxArt.SpawnDust(NPC.Bottom + new Vector2(Main.rand.NextFloat(-reach, reach), -4f), new Vector2(0f, -1f), DustID.TintableDustLighted, BossColors.Storm, 1f, noGravity: false);
		}
		if (Timer >= 65)
			Enter(Pant);
	}
}
