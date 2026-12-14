using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Her own light, in longer forms: a stream of prismatic bolts, walls of ethereal lances, and the sun dance.
	public class EmpressOfLightPatterns : BossPatternNPC
	{
		private const int Damage = 45;

		protected override int BossType => NPCID.HallowBoss;

		// She kills outright in daylight, so the extra attacks stay out of it.
		protected override bool CanAttack(NPC npc) => !Main.dayTime || Main.eclipse;

		// Her dashes and prismatic casts are the fast, invulnerable-looking moments; only attack while she drifts.
		protected override bool Calm(NPC npc) => !npc.dontTakeDamage && npc.velocity.LengthSquared() < 12f * 12f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 270 : 330;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Spin, 140, (_, _) => Bolts()); break;
				case 1: Perform(npc, StageAct.Mark, 150, (_, _) => Lances()); break;
				default: Perform(npc, StageAct.Rise, 200, (boss, _) => SunDance(boss)); break;
			}
		}

		private void Bolts() => Volley(Main.expertMode ? 18 : 14, 5, 6, (boss, aim, i) => {
			Vector2 dir = (-MathHelper.PiOver2 + i * 0.7f).ToRotationVector2();
			Shot(boss, ProjectileID.HallowBossRainbowStreak, boss.Center, dir * 9f, Damage, aim.whoAmI, i % 12 / 12f);
		});

		// Three rows, each from another side; every lance shows its line before it flies.
		private void Lances() => Volley(3, 5, 45, (boss, aim, wave) => {
			float angle = wave * MathHelper.TwoPi / 3f + MathHelper.PiOver4;
			Vector2 dir = angle.ToRotationVector2(), across = dir.RotatedBy(MathHelper.PiOver2);
			for (int i = -3; i <= 3; i++)
				Shot(boss, ProjectileID.FairyQueenLance, aim.Center - dir * 500f + across * i * 110f, Vector2.Zero, Damage, angle, (i + 3) / 7f);
		});

		private static void SunDance(NPC npc) {
			for (int i = 0; i < 6; i++)
				Shot(npc, ProjectileID.FairyQueenSunDance, npc.Center, Vector2.Zero, Damage, i * MathHelper.TwoPi / 6f, npc.whoAmI);
		}
	}
}
