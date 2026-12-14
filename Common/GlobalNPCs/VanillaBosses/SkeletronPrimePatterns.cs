using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The head's spinning ram, a bombardment from the cannon arm and a fan of lasers from the laser arm.
	// A lost arm hands its weapon to the head.
	public class SkeletronPrimePatterns : BossPatternNPC
	{
		private const int Damage = 24;
		private static readonly Dash Ram = new(3, 20f, Aim: 40, Run: 28, Brake: 32, Spin: true);

		protected override int BossType => NPCID.SkeletronPrime;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		// Its spinning charges are fast; hover speeds stay below this.
		protected override bool Calm(NPC npc) => npc.velocity.LengthSquared() < 81f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 270 : 330;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Spin, Ram.Ticks, (_, _) => Charge(Ram)); break;
				case 1: Perform(npc, StageAct.Recoil, 140, (_, _) => Bombs()); break;
				default: Perform(npc, StageAct.Mark, 120, (_, _) => Lasers()); break;
			}
		}

		private static Vector2 Weapon(NPC head, int arm) {
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.type == arm && (int)npc.ai[1] == head.whoAmI) return npc.Center;
			return head.Center;
		}

		private void Bombs() => Volley(Main.expertMode ? 7 : 5, 5, 16, (head, aim, i) => {
			Vector2 from = Weapon(head, NPCID.PrimeCannon);
			Vector2 to = aim.Center + new Vector2((i % 3 - 1) * 130f, 0f);
			Shot(head, ProjectileID.BombSkeletronPrime, from, Lob(from, to, 60f, 0.2f), Damage);
		});

		private void Lasers() => Volley(3, 10, 36, (head, aim, wave) => {
			Vector2 from = Weapon(head, NPCID.PrimeLaser), dir = Toward(from, aim.Center);
			int half = 2 + wave % 2;
			for (int i = -half; i <= half; i++)
				Shot(head, ProjectileID.DeathLaser, from, dir.RotatedBy(i * 0.2f) * 7f, Damage);
		});
	}
}
