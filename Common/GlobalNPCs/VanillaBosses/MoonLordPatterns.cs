using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The hardest fight in the mod. Six extra attacks, one at a time, from the moment its hands are up.
	// As it weakens the pauses shrink and every attack grows.
	public partial class MoonLordPatterns : BossPatternNPC
	{
		private const int LineDamage = 115, BoltDamage = 92;
		private const float Second = 0.6f, Final = 0.3f;

		protected override int BossType => NPCID.MoonLordCore;

		// ai[0] is 0 with hands and head alive, 1 once the core is exposed and 2 while it dies.
		protected override bool CanAttack(NPC npc) => npc.ai[0] is 0f or 1f;

		// Never on top of its own death ray.
		protected override bool Calm(NPC npc) {
			foreach (Projectile projectile in Main.ActiveProjectiles)
				if (projectile.type == ProjectileID.PhantasmalDeathray) return false;
			return true;
		}

		protected override int Interval(NPC npc) => npc.ai[0] == 0f ? 240 : Health(npc) < Final ? 70 : Health(npc) < Second ? 110 : 150;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 6) {
				case 0: Perform(npc, StageAct.Mark, 190, Eyes); break;
				case 1: Perform(npc, StageAct.Recoil, 150, (_, _) => Converges()); break;
				case 2: Perform(npc, StageAct.Shake, 150, (_, _) => BoltRings()); break;
				case 3: Perform(npc, StageAct.Rise, 150, Grid); break;
				case 4: Perform(npc, StageAct.Spin, 170, (boss, _) => Spiral(boss)); break;
				default: Perform(npc, StageAct.Recoil, 160, (_, _) => Barrage()); break;
			}
		}
	}
}
