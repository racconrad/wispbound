using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Players;

namespace Wispbound.Common.Resonance
{
	// Lens: one class reacts differently. Sigil: reactions that use one element change. Rank is 1 to 3.
	// Equipment supplies the ranks on each peer; only the owner applies client rewards.
	public static partial class ReactionEffects
	{
		private static GearId LensOf(HitClass cls) => cls switch {
			HitClass.Melee => GearId.VanguardLens,
			HitClass.Ranged => GearId.MarksmanLens,
			HitClass.Magic => GearId.ArcanistLens,
			_ => GearId.ShepherdLens
		};

		private static int LensRank(ResonancePlayer rp, HitClass cls) => cls == HitClass.None ? 0 : rp.Rank(LensOf(cls));

		// Only reactions that mix two elements count; Resonant Surge has no pair, so no sigil applies.
		private static bool Uses(ReactionId id, Mark element) {
			Span<Mark> marks = stackalloc Mark[2];
			return ReactionCatalog.Ingredients(id, marks) == 2 && (marks[0] == element || marks[1] == element);
		}

		// The rank of the equipped sigil when the reaction uses its element, else 0.
		private static int SigilRank(ResonancePlayer rp, ReactionId id, Mark element) =>
			Uses(id, element) ? rp.Rank(GearInfo.Of(GearRole.Sigil, (int)element - 1)) : 0;

		internal static float GearDamageMult(ResonancePlayer rp, ResonanceHit hit, NPC npc, ReactionId id) {
			float mult = (1f + 0.1f * LensRank(rp, hit.HitClass)) * GearSynergy.Mult(rp);
			for (Mark m = Mark.Haunt; m <= Mark.Void; m++)
				mult *= 1f + 0.12f * SigilRank(rp, id, m);
			if (rp.shardTier > 0 && Uses(id, rp.shardElement)) mult *= 1f + ShardInfo.DamageBonus(rp.shardTier);
			return mult;
		}

		internal static int GearMarkDuration(ResonancePlayer rp, HitClass cls, int ticks) =>
			cls == HitClass.Magic ? (int)(ticks * (1f + 0.25f * rp.Rank(GearId.ArcanistLens))) : ticks;

		internal static int GearCooldown(ResonancePlayer rp, HitClass cls, int cd) =>
			(cls == HitClass.Ranged ? cd - 10 * rp.Rank(GearId.MarksmanLens) : cd) - ShardInfo.CooldownCut(rp.shardTier);

		internal static float GearRadius(ResonancePlayer rp, HitClass cls) =>
			cls == HitClass.Ranged ? 1f + 0.1f * rp.Rank(GearId.MarksmanLens) : 1f;

		internal static void GearOnReaction(NPC npc, ResonanceGlobalNPC state, ResonancePlayer rp, ResonanceHit hit,
			ReactionId id, int damage, float rMult) {
			Color color = ReactionCatalog.ColorFor(id, hit.Mark);
			int lens = LensRank(rp, hit.HitClass);
			if (lens > 0 && hit.HitClass == HitClass.Melee) ApplyShred(npc, 4 + 4 * lens, 240);
			if (lens > 0 && hit.HitClass == HitClass.Summon) Burst(npc, hit.Owner, Math.Max(1, (int)(damage * 0.3f)), color, lens, 1);

			int spore = SigilRank(rp, id, Mark.Spore);
			if (spore > 0 && Main.rand.NextFloat() < 0.1f + 0.3f * spore)
				state.SetMark(hit.Mark, hit.HitClass, GearMarkDuration(rp, hit.HitClass, Resonance.MarkDurationTicks), hit.Owner);
			int shard = SigilRank(rp, id, Mark.Shard);
			if (shard > 0) ApplyShred(npc, 4 + 4 * shard, 300);
			int stat = SigilRank(rp, id, Mark.Static);
			if (stat > 0) Conduct(npc, rp, hit, rMult, stat);
			int hollow = SigilRank(rp, id, Mark.Void);
			if (hollow > 0 && !state.EchoPending)
				state.ScheduleEcho(id, hit.HitClass, 1, hit.Owner, Math.Max(1, (int)(damage * (0.2f + 0.1f * hollow))), 60);
		}

		private static void Conduct(NPC source, ResonancePlayer rp, ResonanceHit hit, float rMult, int maxTargets) {
			int spread = 0;
			Span<int> visited = stackalloc int[3];
			int origin = Resonance.MarkTarget(source).whoAmI;
			foreach (NPC other in Main.ActiveNPCs) {
				if (!Nearby(other, source.Center, rMult)) continue;
				NPC target = Resonance.MarkTarget(other);
				if (target.whoAmI == origin || visited[..spread].Contains(target.whoAmI)) continue;
				visited[spread] = target.whoAmI;
				target.GetGlobalNPC<ResonanceGlobalNPC>().SetMark(hit.Mark, hit.HitClass, GearMarkDuration(rp, hit.HitClass, Resonance.MarkDurationTicks), hit.Owner);
				target.netUpdate = true;
				if (++spread >= maxTargets) break;
			}
		}

		private static void GearClientRewards(Player player, ResonancePlayer rp, ReactionId id, HitClass cls, ref int manaGain) {
			if (cls == HitClass.Magic) manaGain += 10 * rp.Rank(GearId.ArcanistLens);
			int haunt = SigilRank(rp, id, Mark.Haunt);
			if (haunt > 0) TryHeal(player, ref rp.crystalHealCooldown, 2 + haunt * player.statLifeMax2 / 100, 60);
		}
	}
}
