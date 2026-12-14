using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The fire twin: cursed fireballs, its flamethrower sweeping after you, and a long chain of charges.
	// It opens later and waits longer than Retinazer so the twins take turns.
	public class SpazmatismPatterns : BossPatternNPC
	{
		private const int Damage = 22;
		private static readonly Dash Lunges = new(5, 25f, Aim: 20, Run: 18, Brake: 18, Face: true);
		private int age;

		protected override int BossType => NPCID.Spazmatism;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		protected override void Watch(NPC npc, Player target) => age++;

		protected override bool Calm(NPC npc) => age > 300 && npc.velocity.LengthSquared() < 81f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 300 : 360;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0:
					Perform(npc, StageAct.Shake, 110, (_, _) => Volley(Health(npc) < 0.5f ? 8 : 6, 5, 15, (boss, aim, _) => {
						Vector2 dir = Toward(boss.Center, aim.Center);
						boss.rotation = dir.ToRotation() - MathHelper.PiOver2;
						Shot(boss, ProjectileID.CursedFlameHostile, boss.Center + dir * 80f, dir * 10f, Damage);
					}));
					break;
				case 1: {
					float side = npc.Center.X >= target.Center.X ? 280f : -280f;
					Perform(npc, StageAct.Recoil, 150, (_, _) => {
						Hover(new Vector2(side, 0f), 140);
						Volley(30, 35, 3, Flame);
					});
					break;
				}
				default: Perform(npc, StageAct.Spin, Lunges.Ticks, (_, _) => Charge(Lunges)); break;
			}
		}

		private static void Flame(NPC npc, Player target, int puff) {
			Vector2 dir = Toward(npc.Center, target.Center);
			npc.rotation = dir.ToRotation() - MathHelper.PiOver2;
			Shot(npc, ProjectileID.EyeFire, npc.Center + dir * 80f, dir.RotatedByRandom(0.1) * 8f, Damage);
		}
	}
}
