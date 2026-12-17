using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// Her smash from above, rings of her crystal gel, and her court of slimes.
	public class QueenSlimePatterns : BossPatternNPC
	{
		private const int Damage = 34;

		protected override int BossType => NPCID.QueenSlimeBoss;

		// Her slams and dashes are fast; wait for them to end.
		protected override bool Calm(NPC npc) => npc.velocity.Length() < 10f && !Leaping;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 330;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Gesture(npc, StageAct.Shake, LeapTicks, (boss, _) => Leap(boss)); break;
				case 1: Plain(npc, StageAct.Spin, 110, Crystals); break;
				default: Summon(npc, StageAct.Rise, 80, (_, _) => Court()); break;
			}
		}

		protected override void Landed(NPC npc, Player target) {
			Shot(npc, ProjectileID.QueenSlimeSmash, npc.Bottom, Vector2.Zero, Damage);
			Burst(npc, 10, 0f);
		}

		private void Crystals(NPC npc, Player target) {
			float way = target.Center.X < npc.Center.X ? -1f : 1f;
			Volley(2, 1, 24, (queen, _, i) =>
				Shot(queen, ModContent.ProjectileType<SplitCrystal>(), queen.Top, new Vector2(way * (3f + i * 2.5f), -9f), Damage));
		}

		private static void Burst(NPC npc, int count, float turn) {
			for (int i = 0; i < count; i++)
				Shot(npc, ProjectileID.QueenSlimeGelAttack, npc.Center, (turn + i * MathHelper.TwoPi / count).ToRotationVector2() * 8f, Damage);
		}

		private void Court() => Volley(3, 5, 18, (queen, _, i) => Hatch(queen,
			i switch { 0 => NPCID.QueenSlimeMinionBlue, 1 => NPCID.QueenSlimeMinionPink, _ => NPCID.QueenSlimeMinionPurple },
			queen.Center, new Vector2(Main.rand.NextFloat(-6f, 6f), -6f), 3));
	}
}
