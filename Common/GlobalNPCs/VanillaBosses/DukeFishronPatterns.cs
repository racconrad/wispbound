using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The Duke charges and blows bubbles: charges that leave bubbles in their wake, a jet of them from his mouth,
	// and a closing ring of them. Quiet during charges and phase transitions.
	public class DukeFishronPatterns : BossPatternNPC
	{
		protected override int BossType => NPCID.DukeFishron;

		private static bool Enraged(NPC npc) => Health(npc) < 0.5f;

		protected override bool CanAttack(NPC npc) => npc.timeLeft > 60;

		// The boss is invulnerable while it changes phase; charges are far faster than hovering.
		protected override bool Calm(NPC npc) => !npc.dontTakeDamage && npc.velocity.LengthSquared() < 14f * 14f;

		protected override int Interval(NPC npc) => Enraged(npc) ? 250 : 310;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: {
					Dash run = new(Enraged(npc) ? 4 : 3, 28f, Aim: 28, Run: 34, Brake: 26, Level: true);
					Perform(npc, StageAct.Recoil, run.Ticks, (_, _) => Charge(run));
					break;
				}
				case 1: Perform(npc, StageAct.Shake, 110, (_, _) => Jet()); break;
				default: Perform(npc, StageAct.Spin, 100, Ring); break;
			}
		}

		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (tick % 9 == 4) Minion(npc, NPCID.DetonatingBubble, npc.Center, new Vector2(0f, tick % 18 < 9 ? 3f : -3f), 18);
		}

		private void Jet() => Volley(14, 5, 6, (boss, aim, _) => {
			Vector2 dir = Toward(boss.Center, aim.Center).RotatedByRandom(0.45);
			Minion(boss, NPCID.DetonatingBubble, boss.Center + dir * 60f, dir * 9f, 18);
		});

		// Bubbles all around, drifting in, with one side left open.
		private static void Ring(NPC npc, Player target) {
			const int Count = 14;
			int gap = Main.rand.Next(Count);
			for (int i = 0; i < Count; i++) {
				if ((i - gap + Count) % Count < 3) continue;
				Vector2 dir = (i * MathHelper.TwoPi / Count).ToRotationVector2();
				Minion(npc, NPCID.DetonatingBubble, target.Center + dir * 420f, -dir * 3f, 18);
			}
		}
	}
}
