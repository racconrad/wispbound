using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// His own spells, one at a time and in greater number: fireballs, ice mist and the lightning orb.
	public class LunaticCultistPatterns : BossPatternNPC
	{
		private const int Damage = 45;

		protected override int BossType => NPCID.CultistBoss;

		// Held through the ritual (its circle is a projectile) and while illusions or dragon heads are out.
		protected override bool Calm(NPC npc) => !npc.dontTakeDamage && !Active(npc);

		protected override int Interval(NPC npc) => Health(npc) < 0.33f ? 180 : Health(npc) < 0.66f ? 220 : 260;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Shake, 140, (_, _) => Fireballs()); break;
				case 1: Perform(npc, StageAct.Mark, 130, (_, _) => IceMist()); break;
				default: Perform(npc, StageAct.Rise, 220, (boss, _) => Lightning(boss)); break;
			}
		}

		private void Fireballs() => Volley(Main.expertMode ? 12 : 9, 5, 10, (boss, aim, i) => {
			Vector2 dir = Toward(boss.Center, aim.Center).RotatedBy((i % 3 - 1) * 0.28f);
			Shot(boss, ProjectileID.CultistBossFireBall, boss.Center + dir * 40f, dir * 7f, Damage);
		});

		private void IceMist() => Volley(3, 5, 40, (boss, aim, _) =>
			Shot(boss, ProjectileID.CultistBossIceMist, boss.Center, Toward(boss.Center, aim.Center) * 4f, Damage, 0f, 1f));

		private static void Lightning(NPC npc) => Shot(npc, ProjectileID.CultistBossLightningOrb, npc.Center + new Vector2(0f, -110f), Vector2.Zero, Damage);

		private static bool Active(NPC npc) {
			foreach (Projectile projectile in Main.ActiveProjectiles)
				if (projectile.type == ProjectileID.CultistRitual) return true;
			foreach (NPC other in Main.ActiveNPCs)
				if (other.type == NPCID.CultistBossClone || other.type == NPCID.CultistDragonHead) return true;
			return false;
		}
	}
}
