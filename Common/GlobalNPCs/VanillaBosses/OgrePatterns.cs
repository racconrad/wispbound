using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Lobbed spit that rains over a wide patch, rubble torn loose overhead by his pounding, and a shoulder charge.
	public class OgrePatterns : ArmyBossPatterns
	{
		protected override int BossType => NPCID.DD2OgreT2;
		protected override int LaterType => NPCID.DD2OgreT3;

		private static int Damage(NPC npc) => npc.type == NPCID.DD2OgreT2 ? 24 : 36;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 340;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 3 == 2) Perform(npc, StageAct.Shake, 40, (boss, aim) => {
				float way = aim.Center.X < boss.Center.X ? -11f : 11f;
				Volley(36, 0, 1, (ogre, _, i) => {
					ogre.velocity.X = way;
					ogre.netUpdate |= i % 4 == 0;
				});
			});
			else if (step % 3 == 0) Perform(npc, StageAct.Shake, 60, (boss, aim) => {
				Vector2 mouth = boss.Top + new Vector2(boss.direction * 30f, 30f);
				for (int i = -2; i <= 2; i++)
					Dart(boss, BossStyles.OgreSpit, mouth, Lob(mouth, aim.Center + new Vector2(i * 130f, 0f), 70f, 0.25f), 0, Damage(boss));
			});
			else Perform(npc, StageAct.Rise, 150, (_, _) => Volley(8, 0, 14, (boss, aim, i) => {
				Vector2 from = aim.Center + new Vector2(Main.rand.NextFloat(-320f, 320f), -460f);
				Dart(boss, BossStyles.Rock, from, new Vector2(0f, 3f), 36, Damage(boss));
			}));
		}
	}
}
