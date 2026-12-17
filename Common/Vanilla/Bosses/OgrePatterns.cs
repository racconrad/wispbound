using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// Lobbed spit that rains over a wide patch, rubble torn loose overhead by his pounding, and a shoulder charge.
	public class OgrePatterns : ArmyBossPatterns
	{
		protected override int BossType => NPCID.DD2OgreT2;
		protected override int LaterType => NPCID.DD2OgreT3;

		private static int Damage(NPC npc) => npc.type == NPCID.DD2OgreT2 ? 24 : 36;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 340;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 3 == 2) Gesture(npc, StageAct.Shake, 40, (boss, aim) => {
				float way = aim.Center.X < boss.Center.X ? -11f : 11f;
				Volley(36, 0, 1, (ogre, _, i) => {
					ogre.velocity.X = way;
					ogre.netUpdate |= i % 4 == 0;
				});
			});
			else if (step % 3 == 0) Gesture(npc, StageAct.Shake, 60, (boss, aim) => {
				Vector2 mouth = boss.Top + new Vector2(boss.direction * 30f, 30f);
				for (int i = -2; i <= 2; i++)
					Dart(boss, BossStyles.OgreSpit, mouth, Lob(mouth, aim.Center + new Vector2(i * 130f, 0f), 70f, 0.25f), 0, Damage(boss));
			});
			else Gesture(npc, StageAct.Shake, 60, (_, _) => Volley(npc.type == NPCID.DD2OgreT2 ? 2 : 3, 1, 35, (ogre, aim, i) => {
				float way = aim.Center.X < ogre.Center.X ? -1f : 1f;
				Shot(ogre, ModContent.ProjectileType<RollingBoulder>(), ogre.Top + new Vector2(way * 60f, 0f), Vector2.Zero, Damage(ogre), way * (6f + i * 1.5f));
			}));
		}
	}
}
