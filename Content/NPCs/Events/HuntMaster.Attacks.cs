using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.NPCs.Events;

public partial class HuntMaster
{
	private void LineUp(Player target) {
		if (Timer == 0) {
			BossAudio.Play(BossAudio.HuntMasterHornLow, target.Center);
			if (Server) {
				heading = crossQueued ? -heading : (Main.rand.NextBool() ? 1 : -1);
				Spot = target.Center - new Vector2(Wave(42, heading).X, 0f);
				NPC.netUpdate = true;
			}
		}
		if (Spot != Vector2.Zero) {
			Face(NPC.Center.X + heading);
			NPC.velocity = (Spot - NPC.Center) * 0.14f;
		}
		int prep = crossQueued ? 42 : 55;
		PartVfx.Charge(NPC.Center, VfxStyle.Haunt, VfxPalette.For(this), Timer / (float)prep);
		if (Timer >= prep)
			Enter(Gallop);
	}

	private void Charge(Player target) {
		if (Timer == 0) {
			NPC.Center = Spot;
			for (int echo = 1; echo <= 2; echo++)
				Fire(ModContent.ProjectileType<EchoRider>(), Spot, Vector2.Zero, 22, -30f * echo, heading);
		}
		Face(NPC.Center.X + heading);
		NPC.velocity = Wave(Timer + 1, heading) - Wave(Timer, heading);
		if (Timer >= PassTicks) {
			Spot = Vector2.Zero;
			// Phase 2 chains a reverse crossover pass before moving to the next hunting move.
			if (SecondPhase && !crossQueued) {
				crossQueued = true;
				Enter(Ready);
			}
			else {
				crossQueued = false;
				NextCycle();
			}
		}
	}

	private void CallVolley(Player target) {
		if (Timer == 0) {
			BossAudio.Play(BossAudio.HuntMasterHornHigh, target.Center);
			if (Server) {
				heading = Main.rand.NextBool() ? 1 : -1;
				gap = -RowHeight * Main.rand.Next(3);
				Spot = target.Center;
				NPC.netUpdate = true;
			}
		}
		CanterOverhead(target, 300f);
		if (Timer < 60) PartVfx.Charge(NPC.Center, VfxStyle.Haunt, VfxPalette.For(this), Timer / 60f);
		if (Timer == 60) {
			PartVfx.Cast(NPC.Center, Vector2.UnitX * heading, VfxStyle.Haunt, VfxPalette.For(this), 1.4f);
			for (int row = -Rows; row <= Rows; row++) {
				if (!Open(row, gap))
					Fire(ModContent.ProjectileType<HuntArrow>(), Spot + new Vector2(-heading * 800f, row * RowHeight),
						new Vector2(heading * 11f, 0f), 22);
			}
			// Phase 2 threads a delayed phantom rider right through the safe arrow gap.
			if (SecondPhase) {
				Vector2 riderStart = Spot + new Vector2(-Wave(42, -heading).X, gap);
				Fire(ModContent.ProjectileType<EchoRider>(), riderStart, Vector2.Zero, 22, -68f, -heading);
			}
		}
		if (Timer >= 135) {
			Spot = Vector2.Zero;
			NextCycle();
		}
	}

	private void CallPack(Player target) {
		CanterOverhead(target, 260f);
		if (Timer == 0)
			BossAudio.Play(BossAudio.HuntMasterPack, NPC.Center);
		if (Timer < 36) PartVfx.Charge(NPC.Center, VfxStyle.Haunt, VfxPalette.For(this), Timer / 36f);
		if (Timer == 36 || (SecondPhase && Timer == 78)) {
			VfxShake.Cue(target.Center);
			float speed = SecondPhase ? 9f : 7.5f;
			for (int side = -1; side <= 1; side += 2) {
				float x = target.Center.X + side * 440f;
				Vector2 floor = EventWorld.Ground(x, target.Center.Y - 120f);
				Fire(ModContent.ProjectileType<HuntHound>(), floor - new Vector2(0f, 18f),
					Vector2.Zero, 20, -side, speed);
			}
		}
		if (Timer >= (SecondPhase ? 145 : 115))
			NextCycle();
	}
}
