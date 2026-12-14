using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Closed bulb: seed bursts and bouncing thorn balls. Once it opens it hunts: spores and lunges.
	public class PlanteraPatterns : BossPatternNPC
	{
		private const int Damage = 30;
		private static readonly Dash Lunges = new(3, 17f, Aim: 36, Run: 26, Brake: 30);

		protected override int BossType => NPCID.Plantera;

		private static bool Open(NPC npc) => Health(npc) < 0.5f;

		protected override bool CanAttack(NPC npc) => npc.timeLeft > 60;

		// Plantera charges fast; hovering and drifting stay well below this speed.
		protected override bool Calm(NPC npc) => npc.velocity.LengthSquared() < 8f * 8f;

		protected override int Interval(NPC npc) => Open(npc) ? 260 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 2 == 0) {
				if (Open(npc)) Perform(npc, StageAct.Recoil, Lunges.Ticks, (_, _) => Charge(Lunges));
				else Perform(npc, StageAct.Shake, 130, (_, _) => Seeds());
			}
			else if (Open(npc)) Perform(npc, StageAct.Spin, 110, (_, _) => Spores());
			else Perform(npc, StageAct.Rise, 120, (_, _) => ThornBalls());
		}

		// Three bursts of seeds, the poison ones in the middle.
		private void Seeds() => Volley(12, 5, 10, (boss, aim, i) => {
			Vector2 dir = Toward(boss.Center, aim.Center).RotatedBy((i % 4 - 1.5f) * 0.14f);
			Shot(boss, i % 4 is 1 or 2 ? ProjectileID.PoisonSeedPlantera : ProjectileID.SeedPlantera, boss.Center + dir * 50f, dir * 11f, Damage);
		});

		private void ThornBalls() => Volley(4, 5, 24, (boss, aim, _) =>
			Shot(boss, ProjectileID.ThornBall, boss.Center, Toward(boss.Center, aim.Center).RotatedByRandom(0.4) * 9f, Damage));

		private void Spores() => Volley(10, 5, 9, (boss, _, i) => {
			Vector2 dir = (i * MathHelper.TwoPi / 10f).ToRotationVector2();
			Minion(boss, NPCID.Spore, boss.Center + dir * 60f, dir * 5f, 12);
		});
	}
}
