using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// His own dark bolts gathered around him, skulls called down over whoever defends, and skeletons raised beside them.
	public class DarkMagePatterns : ArmyBossPatterns
	{
		protected override int BossType => NPCID.DD2DarkMageT1;
		protected override int LaterType => NPCID.DD2DarkMageT3;

		private static int Damage(NPC npc) => npc.type == NPCID.DD2DarkMageT1 ? 10 : 32;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 240 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 3 == 2) Perform(npc, StageAct.Rise, 90, (boss, aim) => {
				int bones = boss.type == NPCID.DD2DarkMageT1 ? NPCID.DD2SkeletonT1 : NPCID.DD2SkeletonT3;
				for (int side = -1; side <= 1; side += 2)
					Minion(boss, bones, aim.Center + new Vector2(side * 180f, -60f), Vector2.Zero, 6);
			});
			else if (step % 3 == 0) Perform(npc, StageAct.Spin, 80, (boss, aim) => {
				int count = boss.type == NPCID.DD2DarkMageT1 ? 6 : 10;
				for (int i = 0; i < count; i++) {
					Vector2 around = (i * MathHelper.TwoPi / count).ToRotationVector2();
					Dart(boss, BossStyles.DarkBolt, boss.Center + around * 70f, around * 7f, 40 + i * 4, Damage(boss));
				}
			});
			else Perform(npc, StageAct.Rise, 130, (_, _) => Volley(7, 0, 12, (boss, aim, i) => {
				Vector2 from = aim.Center + new Vector2(Main.rand.NextFloat(-260f, 260f), -420f);
				Dart(boss, BossDart.Style.Skull, from, Toward(from, aim.Center) * 6f, 30, Damage(boss));
			}));
		}
	}
}
