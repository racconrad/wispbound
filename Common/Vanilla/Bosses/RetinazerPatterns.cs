using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// The gunner twin: it circles while firing inward, leaves lenses that shoot on their own, and charges.
	public class RetinazerPatterns : BossPatternNPC
	{
		private const int Damage = 22, OrbitTicks = 150;
		private static readonly Dash Lunges = new(3, 24f, Aim: 30, Run: 18, Face: true);

		protected override int BossType => NPCID.Retinazer;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		// Its dashes are fast; hover speeds stay below this.
		protected override bool Calm(NPC npc) => npc.velocity.LengthSquared() < 81f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 270 : 320;

		// The second form fires the heavy laser.
		private static int Laser(NPC npc) => npc.ai[0] >= 3f ? ProjectileID.DeathLaser : ProjectileID.EyeLaser;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Mark, OrbitTicks + 30, Orbit); break;
				case 1: Perform(npc, StageAct.Rise, 160, (_, _) => Lenses(Health(npc) < 0.5f ? 8 : 5)); break;
				default: Perform(npc, StageAct.Recoil, Lunges.Ticks, (_, _) => Charge(Lunges)); break;
			}
		}

		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (tick == 0) Trail(npc, MechTrail.Look.Retinazer, Lunges.Run);
		}

		private void Orbit(NPC npc, Player target) {
			float start = (npc.Center - target.Center).ToRotation();
			float turn = npc.Center.X >= target.Center.X ? 1f : -1f;
			Trail(npc, MechTrail.Look.Retinazer, OrbitTicks);
			Volley(OrbitTicks / 6, 1, 6, (boss, _, i) =>
				Hover((start + turn * i * MathHelper.TwoPi * 6 / OrbitTicks).ToRotationVector2() * 340f, 8));
			Volley(Health(npc) < 0.5f ? 14 : 10, 30, Health(npc) < 0.5f ? 8 : 12, (boss, aim, _) => {
				Vector2 dir = Toward(boss.Center, aim.Center);
				boss.rotation = dir.ToRotation() - MathHelper.PiOver2;
				Shot(boss, Laser(boss), boss.Center + dir * 80f, dir * 7f, Damage);
			});
		}

		private void Lenses(int count) => Volley(count, 1, 16, (npc, target, _) =>
			Hazard(npc, MechCharge.Kind.Lens, target.Center + Main.rand.NextVector2CircularEdge(320f, 260f), Vector2.Zero, 0, 50, Damage));
	}
}
