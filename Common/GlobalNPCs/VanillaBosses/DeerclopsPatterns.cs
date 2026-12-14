using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Its own three attacks in bigger forms: ice spikes running along the ground, rubble thrown in a spread,
	// and the shadow hands.
	public class DeerclopsPatterns : BossPatternNPC
	{
		private const int Damage = 20;

		protected override int BossType => NPCID.Deerclops;

		protected override int Interval(NPC npc) => Health(npc) < 0.4f ? 240 : 300;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Shake, 100, Spikes); break;
				case 1: Perform(npc, StageAct.Recoil, 110, (_, _) => Rubble()); break;
				default: Perform(npc, StageAct.Rise, 130, (_, _) => ShadowHands()); break;
			}
		}

		// A wave of spikes runs from its feet, each taller than the last; angry, it runs both ways.
		private void Spikes(NPC npc, Player target) {
			int toward = target.Center.X >= npc.Center.X ? 1 : -1;
			foreach (int side in Health(npc) < 0.4f ? new[] { toward, -toward } : new[] { toward }) {
				int way = side;
				Volley(12, 5, 5, (boss, _, i) => {
					Vector2 at = Ground(new Vector2(boss.Center.X + way * (70f + i * 48f), boss.Bottom.Y - 96f));
					Shot(boss, ProjectileID.DeerclopsIceSpike, at, new Vector2(way * 0.25f, -1f), Damage, 0f, 0.9f + i * 0.05f);
				});
			}
		}

		private void Rubble() => Volley(Main.expertMode ? 12 : 9, 5, 6, (boss, aim, _) => {
			Vector2 from = boss.Top + new Vector2(boss.direction * 40f, 20f);
			Vector2 to = aim.Center + new Vector2(Main.rand.NextFloat(-220f, 220f), 0f);
			Shot(boss, ProjectileID.DeerclopsRangedProjectile, from, Lob(from, to, 55f, 0.2f), Damage, 0f, Main.rand.Next(6));
		});

		private void ShadowHands() => Volley(Main.expertMode ? 6 : 4, 5, 20, (boss, aim, _) => {
			Projectile.RandomizeInsanityShadowFor(aim, true, out Vector2 at, out Vector2 velocity, out float ai0, out float ai1);
			Shot(boss, ProjectileID.InsanityShadowHostile, at, velocity, Damage, ai0, ai1);
		});
	}
}
