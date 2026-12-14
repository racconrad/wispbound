using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The gunner twin: a rapid burst from the side, a strafing run overhead, and its charges.
	public class RetinazerPatterns : BossPatternNPC
	{
		private const int Damage = 22;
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
				case 0: {
					float side = npc.Center.X >= target.Center.X ? 420f : -420f;
					Perform(npc, StageAct.Mark, 130, (_, _) => {
						Hover(new Vector2(side, -40f), 130);
						Volley(Health(npc) < 0.5f ? 12 : 9, 30, 8, Fire);
					});
					break;
				}
				case 1:
					Perform(npc, StageAct.Rise, 150, (_, _) => {
						Hover(new Vector2(-460f, -300f), 40);
						Later(40, (_, _) => Hover(new Vector2(460f, -300f), 100));
						Volley(8, 50, 12, Fire);
					});
					break;
				default: Perform(npc, StageAct.Recoil, Lunges.Ticks, (_, _) => Charge(Lunges)); break;
			}
		}

		private static void Fire(NPC npc, Player target, int shot) {
			Vector2 dir = Toward(npc.Center, target.Center);
			npc.rotation = dir.ToRotation() - MathHelper.PiOver2;
			Shot(npc, Laser(npc), npc.Center + dir * 80f, dir * 11f, Damage);
		}
	}
}
