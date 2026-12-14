using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The body slam of the heavy jumpers: rise over the player, hang trembling, drop.
	public abstract partial class BossPatternNPC
	{
		private const int RiseTicks = 45, HangTicks = 34, MaxDiveTicks = 90;
		protected const int LeapTicks = RiseTicks + HangTicks + 60;
		private int leap, leapClock;

		protected bool Leaping => leap > 0;

		protected void Leap(NPC npc) => NextLeap(npc, 1);

		protected virtual void Landed(NPC npc, Player target) { }

		private void TickLeap(NPC npc, Player target) {
			if (!Leaping) return;
			leapClock++;
			if (leap == 1) {
				npc.velocity = (target.Center + new Vector2(0f, -320f) - npc.Center) * 0.08f;
				if (leapClock >= RiseTicks) NextLeap(npc, 2);
			}
			else if (leap == 2) {
				npc.velocity = new Vector2((leapClock % 4 < 2 ? 1f : -1f) * (1f + 4f * leapClock / HangTicks), 0f);
				if (leapClock >= HangTicks) NextLeap(npc, 3);
			}
			else {
				npc.velocity = new Vector2(0f, Math.Min(30f, npc.velocity.Y + 2.2f + leapClock * 0.25f));
				// landed: vanilla collision zeroed the fall, or it never found ground
				if (npc.collideY || leapClock > MaxDiveTicks) {
					npc.velocity = Vector2.Zero;
					NextLeap(npc, 0);
					GroundCrack.Open(npc.Bottom, Color.Orange, true, npc.width > 100 ? 1 : 0);
					Landed(npc, target);
				}
			}
			if (leapClock % 6 == 0) npc.netUpdate = true;
		}

		private void NextLeap(NPC npc, int stage) {
			leap = stage;
			leapClock = 0;
			npc.netUpdate = true;
		}
	}
}
