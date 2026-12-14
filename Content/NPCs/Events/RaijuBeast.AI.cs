using Wispbound.Common.Vfx;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Events;

public partial class RaijuBeast
{
	protected override void Act(Player target) {
		switch (State) {
			case SnapHop:
				RunSnapHops(target);
				break;
			case Aim:
				PrepareFork(target);
				break;
			case Ride:
				RideFork();
				break;
			case BallCoil:
				CastThunderBalls(target);
				break;
			case Dive:
				RunDive(target);
				break;
			case Crackle:
				ChargeDischarge();
				break;
			default:
				NPC.velocity = Vector2.Zero;
				if (Timer >= (SecondPhase ? 44 : 60))
					Enter(SnapHop);
				break;
		}
	}

	// Kinetic staccato air-hops with brief spark coils instead of smooth hovering.
	private void RunSnapHops(Player target) {
		NPC.noTileCollide = true;
		int phase = Timer % 22;
		if (phase == 0) {
			if (hopsDone >= 2) {
				hopsDone = 0;
				int next = (cycleStep++ % 3) switch {
					0 => Aim,
					1 => BallCoil,
					_ => Dive,
				};
				Enter(next);
				return;
			}
			if (Server) {
				float side = hopsDone == 0 ? (NPC.Center.X < target.Center.X ? -1f : 1f) : (NPC.Center.X < target.Center.X ? 1f : -1f);
				hopGoal = target.Center + new Vector2(side * Main.rand.NextFloat(190f, 290f), -Main.rand.NextFloat(90f, 190f));
				NPC.netUpdate = true;
			}
			BossAudio.Play(BossAudio.RaijuSnap, NPC.Center);
		}
		if (phase < 10) {
			NPC.velocity = Vector2.Zero;
			Face(target.Center.X);
			if (!Main.dedServ && phase % 3 == 0)
				VfxArt.SpawnDust(NPC.Center + Main.rand.NextVector2Circular(18f, 14f), Vector2.Zero, DustID.TintableDustLighted, BossColors.Storm, 1f);
		}
		else {
			NPC.velocity = (hopGoal - NPC.Center) * 0.24f;
			Face(hopGoal.X);
			if (phase == 21)
				hopsDone++;
		}
	}
}
