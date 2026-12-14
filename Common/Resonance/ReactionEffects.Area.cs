using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		private static void Area(NPC primary, int owner, int damage, int buffId, bool pushOut, float rMult) {
			Vector2 center = primary.Center;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!Nearby(npc, center, rMult)) continue;
				if (buffId > 0 && (!npc.boss || buffId != BuffID.Confused))
					npc.AddBuff(buffId, 240);
				if (pushOut && !npc.boss && npc.knockBackResist > 0f) {
					Vector2 dir = (npc.Center - center).SafeNormalize(Vector2.Zero);
					npc.velocity += dir * 8f * npc.knockBackResist;
					if (Main.netMode == NetmodeID.Server) npc.netUpdate = true;
				}
				Strike(npc, owner, damage);
			}
		}

		private static void PullArea(NPC primary, int owner, int damage, int shredAmt, int shredTicks, float rMult) {
			Vector2 center = primary.Center;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!Nearby(npc, center, rMult)) continue;
				ApplyShred(npc, shredAmt, shredTicks);
				if (!npc.boss && npc.knockBackResist > 0f) {
					Vector2 dir = (center - npc.Center).SafeNormalize(Vector2.Zero);
					npc.velocity += dir * 10f * npc.knockBackResist;
					if (Main.netMode == NetmodeID.Server) npc.netUpdate = true;
				}
				Strike(npc, owner, damage);
			}
		}

		private static int[] Chain(NPC primary, int owner, int damage, int maxTargets, float falloff, float rMult) {
			Vector2 center = primary.Center;
			Vector2 prev = center;
			var hit = new HashSet<int> { primary.whoAmI };
			var path = new List<int>(maxTargets) { primary.whoAmI };
			int curDmg = Math.Max(1, damage);
			Strike(primary, owner, curDmg);

			for (int jump = 1; jump < maxTargets; jump++) {
				NPC next = null;
				float closest = float.MaxValue;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!Nearby(npc, center, rMult) || hit.Contains(npc.whoAmI)) continue;
					float dist = Vector2.DistanceSquared(npc.Center, prev);
					if (dist < closest) { next = npc; closest = dist; }
				}
				if (next == null) break;
				curDmg = Math.Max(1, (int)(curDmg * falloff));
				prev = next.Center;
				hit.Add(next.whoAmI);
				path.Add(next.whoAmI);
				Strike(next, owner, curDmg);
			}
			return path.ToArray();
		}

		private static void ApplyShred(NPC npc, int amount, int ticks) {
			if (!Valid(npc)) return;
			ResonanceGlobalNPC state = npc.GetGlobalNPC<ResonanceGlobalNPC>();
			state.armorShredAmount = Math.Max(state.armorShredAmount, amount);
			state.armorShredTicks = Math.Max(state.armorShredTicks, ticks);
			npc.netUpdate = true;
		}

		private static void RefreshNearbyMarks(Vector2 center, float radius, int bonusTicks) {
			float r2 = radius * radius;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!Valid(npc) || Vector2.DistanceSquared(npc.Center, center) > r2) continue;
				ResonanceGlobalNPC state = npc.GetGlobalNPC<ResonanceGlobalNPC>();
				for (int i = 0; i < ResonanceGlobalNPC.MaxSlots; i++) {
					if (state.slotTicks[i] <= 0 || state.slotTicks[i] >= 450) continue;
					state.slotTicks[i] = Math.Min(450, state.slotTicks[i] + bonusTicks);
					npc.netUpdate = true;
				}
			}
		}
	}
}
