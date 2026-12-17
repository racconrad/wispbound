using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// He hops and sheds slimes, so that is what he does more of: a slam from above, three heavy bounces, and his court.
	public partial class KingSlimePatterns : BossPatternNPC
	{
		private const int Damage = 10;
		private int hops, hopWait, airTicks;
		private float hopSpeed;

		protected override int BossType => NPCID.KingSlime;

		// ai[1] of 5 and 6 are the teleport.
		protected override bool Calm(NPC npc) => npc.ai[1] < 5f && npc.velocity.Y == 0f && !Leaping && hops == 0;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 360 : 440;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Gesture(npc, StageAct.Shake, LeapTicks, (boss, _) => Leap(boss)); break;
				case 1: Gesture(npc, StageAct.Recoil, 220, (_, _) => { hops = 3; hopWait = 1; airTicks = 0; }); break;
				default: Plain(npc, StageAct.Rise, 90, Bouncing); break;
			}
		}

		protected override void Watch(NPC npc, Player target) {
			if (hops == 0) return;
			if (airTicks > 0) {
				airTicks++;
				npc.velocity.X = hopSpeed;
				if (airTicks > 10 && npc.velocity.Y == 0f || airTicks > 150) {
					airTicks = 0;
					npc.velocity.X = 0f;
					hops--;
					hopWait = 24;
					Spray(npc, 2);
				}
				return;
			}
			if (--hopWait > 0) return;
			hopSpeed = MathHelper.Clamp((target.Center.X - npc.Center.X) / 55f, -9f, 9f);
			// each bounce higher than the last
			npc.velocity = new Vector2(hopSpeed, -9f - (3 - hops) * 2f);
			airTicks = 1;
			npc.netUpdate = true;
		}

		protected override void Landed(NPC npc, Player target) => Spray(npc, Main.expertMode ? 6 : 4);

		// Gel erupts from the floor in pairs, outward from where he came down.
		private static void Spray(NPC npc, int columns) {
			for (int i = 1; i <= columns; i++)
				for (int side = -1; side <= 1; side += 2) {
					Vector2 at = Ground(new Vector2(npc.Center.X + side * (npc.width * 0.5f + i * 52f), npc.Bottom.Y - 64f)) - new Vector2(0f, 12f);
					Dart(npc, BossDart.Style.Gel, at, new Vector2(0f, -11f), 6 + i * 6, Damage);
				}
		}

		private static void Bouncing(NPC npc, Player target) {
			int count = Main.expertMode ? 7 : 5;
			for (int i = 0; i < count; i++)
				Shot(npc, ModContent.ProjectileType<BounceGel>(), npc.Top, new Vector2((i - (count - 1) / 2f) * 2.4f, -7f - i % 2 * 2f), Damage);
		}
	}
}
