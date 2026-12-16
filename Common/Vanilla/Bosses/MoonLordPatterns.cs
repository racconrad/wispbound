using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// The hardest fight in the mod. Extra attacks one at a time, each phase with its own, never stacked: the first
	// belongs to the hands and head, the second to the bared core. As it weakens the pauses shrink and attacks grow.
	public partial class MoonLordPatterns : BossPatternNPC
	{
		private const int LineDamage = 115, BoltDamage = 92;
		private const float Second = 0.6f, Final = 0.3f;

		protected override int BossType => NPCID.MoonLordCore;

		// ai[0] is 0 with hands and head alive, 1 once the core is exposed and 2 while it dies.
		protected override bool CanAttack(NPC npc) => npc.ai[0] is 0f or 1f;

		protected override Player Pick(NPC npc) => Victim(npc);

		// Never on top of its own death ray or spheres, nor while the last attack can still hit.
		protected override bool Calm(NPC npc) {
			Player target = Victim(npc);
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.type is ProjectileID.PhantasmalDeathray or ProjectileID.PhantasmalSphere) return false;
				if (projectile.ModProjectile is BossLine or PartMove) return false;
				if (projectile.ModProjectile is BossDart dart && (dart.Pending || target != null && projectile.Distance(target.Center) < 700f)) return false;
			}
			return true;
		}

		protected override int Interval(NPC npc) => npc.ai[0] == 0f ? 260 : Health(npc) < Final ? 140 : Health(npc) < Second ? 170 : 200;

		protected override void Attack(NPC npc, Player target, int step) {
			NextVictim(npc);
			if (npc.ai[0] == 0f) HandsAndHead(npc, step);
			else BaredCore(npc, step);
		}

		private void HandsAndHead(NPC npc, int step) {
			switch (step % 5) {
				case 0: Perform(npc, StageAct.Recoil, 160, (_, _) => Barrage()); break;
				case 1: Perform(npc, StageAct.Recoil, 150, (_, _) => Converges()); break;
				case 2: Perform(npc, StageAct.Mark, 190, Eyes); break;
				case 3 when Hands(npc).Count > 0: Perform(npc, StageAct.Rise, 210, (_, _) => HandBeams()); break;
				default: Perform(npc, StageAct.Shake, 150, (_, _) => BoltRings()); break;
			}
		}

		private void BaredCore(NPC npc, int step) {
			bool eyes = NPC.AnyNPCs(NPCID.MoonLordFreeEye);
			switch (step % 5) {
				case 0 when eyes: Perform(npc, StageAct.Shake, 180, (_, _) => EyeDashes()); break;
				case 1: Perform(npc, StageAct.Spin, 170, (boss, _) => Spiral(boss)); break;
				case 2 when eyes: Perform(npc, StageAct.Mark, 170, EyeTriangle); break;
				case 4: Perform(npc, StageAct.Rise, 150, Grid); break;
				default: Perform(npc, StageAct.Mark, 190, Eyes); break;
			}
		}
	}
}
