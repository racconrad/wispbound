using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// What the machine worm does: lasers rippling down its body, probes breaking off it, and a full-speed ram.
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
				case 0: Perform(npc, StageAct.Shake, 110, (boss, _) => Ripple(boss)); break;
				case 1: Perform(npc, StageAct.Recoil, Ram.Ticks, (_, _) => Charge(Ram)); break;
				default: Perform(npc, StageAct.Mark, 80, (boss, _) => Probes(boss)); break;
			}
		}

		// A wave of lasers from head to tail.
		private void Ripple(NPC npc) {
			int order = 0, most = Health(npc) < 0.5f ? 14 : 10;
			foreach (NPC segment in Main.ActiveNPCs) {
				if (segment.type != NPCID.TheDestroyerBody || segment.whoAmI % 4 != 0 || order >= most) continue;
				int index = segment.whoAmI;
				Later(1 + order++ * 7, (head, aim) => {
					NPC from = Main.npc[index];
					if (from.active && from.type == NPCID.TheDestroyerBody)
						Shot(head, ProjectileID.DeathLaser, from.Center, Toward(from.Center, aim.Center) * 9f, Damage);
				});
			}
		}

		private void Probes(NPC npc) {
			int order = 0;
			foreach (NPC segment in Main.ActiveNPCs) {
				if (segment.type != NPCID.TheDestroyerBody || segment.whoAmI % 7 != 0 || order >= 4) continue;
				int index = segment.whoAmI;
				Later(1 + order++ * 14, (head, _) => {
					if (Main.npc[index].active) Minion(head, NPCID.Probe, Main.npc[index].Center, new Vector2(0f, -6f), 7);
				});
			}
		}
	}
}
