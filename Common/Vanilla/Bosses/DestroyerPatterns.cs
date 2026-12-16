using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// What the machine worm does: mines shed by its body, a firing ring of probes, and a full-speed ram.
	public class DestroyerPatterns : BossPatternNPC
	{
		private const int Damage = 24;
		private static readonly Dash Ram = new(2, 26f, Aim: 50, Run: 36, Brake: 40);

		protected override int BossType => NPCID.TheDestroyer;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		protected override bool Calm(NPC npc) => !Dashing;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 270 : 330;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Shake, 220, (boss, aim) => Mines(boss, aim)); break;
				case 1: Perform(npc, StageAct.Recoil, Ram.Ticks, (_, _) => Charge(Ram)); break;
				default: Perform(npc, StageAct.Mark, 120, Ring); break;
			}
		}

		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (tick == 0) Trail(npc, MechTrail.Look.Destroyer, Ram.Run);
		}

		// Segments from the tail forward fling a mine near the player; they go off in that order.
		private void Mines(NPC npc, Player target) {
			int most = Health(npc) < 0.5f ? 14 : 9, order = 0;
			for (int i = Main.maxNPCs - 1; i >= 0 && order < most; i--) {
				NPC segment = Main.npc[i];
				if (!segment.active || segment.type != NPCID.TheDestroyerBody || segment.realLife != npc.whoAmI || i % 4 != 0) continue;
				Vector2 spot = target.Center + Main.rand.NextVector2Circular(360f, 260f);
				Hazard(npc, MechCharge.Kind.Mine, segment.Center, (spot - segment.Center) / 40f, 40, 30 + order++ * 9, Damage);
			}
		}

		// Probes close a ring around where the player stands and fire at its centre together.
		private static void Ring(NPC npc, Player target) {
			int count = Health(npc) < 0.5f ? 10 : 7;
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) {
				Vector2 out_ = (start + i * MathHelper.TwoPi / count).ToRotationVector2();
				Hazard(npc, MechCharge.Kind.Probe, target.Center + out_ * 360f, -out_, 0, 60, Damage);
			}
		}
	}
}
