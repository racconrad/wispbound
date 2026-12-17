using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// His own dark bolts gathered around him, skulls called down over whoever defends, and skeletons raised beside them.
	public class DarkMagePatterns : ArmyBossPatterns
	{
		protected override int BossType => NPCID.DD2DarkMageT1;
		protected override int LaterType => NPCID.DD2DarkMageT3;

		private static int Damage(NPC npc) => npc.type == NPCID.DD2DarkMageT1 ? 10 : 32;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 240 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 3 == 2) Summon(npc, StageAct.Rise, 90, (boss, aim) => {
				int bones = boss.type == NPCID.DD2DarkMageT1 ? NPCID.DD2SkeletonT1 : NPCID.DD2SkeletonT3;
				for (int side = -1; side <= 1; side += 2)
					Hatch(boss, bones, aim.Center + new Vector2(side * 180f, -60f), Vector2.Zero, 6);
			});
			else if (step % 3 == 0) Plain(npc, StageAct.Spin, 80, (boss, aim) => {
				int count = boss.type == NPCID.DD2DarkMageT1 ? 6 : 10;
				for (int i = 0; i < count; i++) {
					Vector2 around = (i * MathHelper.TwoPi / count).ToRotationVector2();
					Dart(boss, BossStyles.DarkBolt, boss.Center + around * 70f, around * 7f, 40 + i * 4, Damage(boss));
				}
			});
			else Plain(npc, StageAct.Rise, 130, (_, _) => Volley(6, 1, 8, (boss, aim, i) => {
				Vector2 launch = Toward(boss.Center, aim.Center).RotatedBy((i - 2.5f) * 0.3f) * 13f;
				Shot(boss, ModContent.ProjectileType<ReturningScythe>(), boss.Center, Vector2.Zero, Damage(boss), launch.X, launch.Y);
			}));
		}
	}
}
