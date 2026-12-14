using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// It charges and it calls servants: a chain of lunges, level passes that shed servants, and a ring of them.
	public class EyeOfCthulhuPatterns : BossPatternNPC
	{
		protected override int BossType => NPCID.EyeofCthulhu;

		private static bool SecondForm(NPC npc) => npc.ai[0] >= 3f;

		// Quiet while it flees at dawn or spins into its second form.
		protected override bool CanAttack(NPC npc) => !Main.dayTime && (npc.ai[0] == 0f || SecondForm(npc));

		// Only while hovering: never on top of a charge, including the Expert and Master rapid dashes.
		protected override bool Calm(NPC npc) => npc.ai[1] == 0f && !Dashing;

		protected override int Interval(NPC npc) => SecondForm(npc) ? 340 : 360;

		protected override void Attack(NPC npc, Player target, int step) {
			bool second = SecondForm(npc);
			switch (step % 3) {
				case 0: {
					Dash chain = second ? new Dash(4, 36f, Aim: 28, Run: 16, Brake: 34, Face: true) : new Dash(3, 25f, Run: 20, Face: true);
					Perform(npc, StageAct.Recoil, chain.Ticks, (_, _) => Charge(chain));
					break;
				}
				case 1: {
					Dash pass = new(2, second ? 24f : 18f, Aim: 45, Run: 48, Level: true, Face: true);
					Perform(npc, StageAct.Shake, pass.Ticks, (_, _) => Charge(pass));
					break;
				}
				default: Perform(npc, StageAct.Spin, 40, (boss, _) => Ring(boss)); break;
			}
		}

		// Only the level passes leave servants behind.
		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (npc.velocity.Y == 0f && tick % 16 == 8) Minion(npc, NPCID.ServantofCthulhu, npc.Center, new Vector2(0f, -4f), 8);
		}

		private static void Ring(NPC npc) {
			for (int i = 0; i < 5; i++) {
				Vector2 dir = (i * MathHelper.TwoPi / 5f).ToRotationVector2();
				Minion(npc, NPCID.ServantofCthulhu, npc.Center + dir * 90f, dir * 5f, 9);
			}
		}
	}
}
