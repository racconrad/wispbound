using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// A fan of her fire from the mouth, a curtain of it that sweeps across the ground she covets, and a ring around her.
	public class BetsyPatterns : ArmyBossPatterns
	{
		private const int Damage = 40;

		protected override int BossType => NPCID.DD2Betsy;

		protected override bool Calm(NPC npc) => npc.velocity.Length() < 10f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 340;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 3 == 2) Perform(npc, StageAct.Spin, 90, (boss, aim) => {
				for (int i = 0; i < 14; i++) {
					Vector2 around = (i * MathHelper.TwoPi / 14f).ToRotationVector2();
					FoeShot.Spawn(boss, ProjectileID.DD2BetsyFireball, boss.Center + around * 110f, around * 7f, 45, Flight.Straight, Damage);
				}
			});
			else if (step % 3 == 0) Perform(npc, StageAct.Shake, 60, (boss, aim) => {
				int side = Health(boss) < 0.5f ? 4 : 3;
				Vector2 mouth = boss.Center + new Vector2(boss.direction * 60f, 0f), dir = Toward(mouth, aim.Center);
				for (int i = -side; i <= side; i++)
					Dart(boss, BossStyles.BetsyFire, mouth, dir.RotatedBy(i * 0.17f) * 9f, 24, Damage);
			});
			else Perform(npc, StageAct.Rise, 150, (boss, aim) => {
				int from = Main.rand.NextBool() ? 1 : -1;
				Vector2 above = aim.Center + new Vector2(0f, -480f);
				Volley(11, 0, 9, (queen, _, i) =>
					Dart(queen, BossStyles.BetsyFire, above + new Vector2(from * (i - 5) * 110f, 0f), new Vector2(0f, 7f), 30, Damage));
			});
		}
	}
}
