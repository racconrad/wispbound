using System;
using BitOperations = System.Numerics.BitOperations;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance.Ui;
using Wispbound.Common.Systems;
using Wispbound.Content.Buffs;

namespace Wispbound.Common.Resonance
{
	public static class Resonance
	{
		public const int MarkDurationTicks = 300;
		public const int EchoDelayTicks = 20;
		public const int MinCooldownTicks = 25;

		public static Color ColorFor(Mark mark) => mark switch {
			Mark.Haunt => new Color(80, 235, 255),
			Mark.Spore => new Color(90, 225, 110),
			Mark.Shard => new Color(255, 115, 210),
			Mark.Static => new Color(255, 230, 80),
			Mark.Void => new Color(180, 95, 255),
			_ => Color.White
		};

		public static void Apply(NPC npc, Mark mark, int owner, int hitDamage) =>
			SubmitHit(npc, new ResonanceHit { Mark = mark, HitClass = HitClass.None, Owner = owner, Damage = hitDamage });

		public static void SubmitHit(NPC npc, ResonanceHit hit) {
			if (hit.Mark == Mark.None || !CanMark(npc) || hit.Owner < 0 || hit.Owner >= Main.maxPlayers)
				return;
			if (Main.netMode != NetmodeID.Server && hit.Owner == Main.myPlayer) ResonanceHints.FirstMark(hit.Mark);
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				ResonanceNet.SendApplyMark(npc, hit);
				return;
			}
			ResolveAuthoritative(npc, hit);
		}

		public static void ResolveAuthoritative(NPC hitNpc, ResonanceHit hit) {
			if ((uint)hit.Owner >= Main.maxPlayers || hit.Mark is < Mark.Haunt or > Mark.Void) return;
			NPC stateNpc = MarkTarget(hitNpc);
			Player player = Main.player[hit.Owner];
			if (!player.active || player.dead) return;

			ResonanceGlobalNPC state = stateNpc.GetGlobalNPC<ResonanceGlobalNPC>();
			ResonancePlayer rPlayer = player.GetModPlayer<ResonancePlayer>();

			// The pause after a reaction is strict: the enemy takes no aura until it ends.
			if (state.reactionCooldown > 0) return;
			if (state.CountActiveMarks() > 0 && TryFireReaction(hitNpc, stateNpc, state, rPlayer, hit))
				return;

			if (hit.IsMinion && !hit.IsWhip && state.minionCooldown > 0) return;

			int duration = ReactionEffects.GearMarkDuration(rPlayer, hit.HitClass,
				hit.IsCloseMelee ? (int)(MarkDurationTicks * 1.5f) : MarkDurationTicks);
			state.SetMark(hit.Mark, hit.HitClass, duration, hit.Owner);
			if (hit.IsMinion && !hit.IsWhip) state.minionCooldown = 45;
			if (hit.Mark != state.lastSameMark) { state.lastSameMark = hit.Mark; state.sameHits = 1; }
			else if (state.sameHits < 2) state.sameHits++;
			stateNpc.netUpdate = true;
		}

		private static bool TryFireReaction(NPC hitNpc, NPC stateNpc, ResonanceGlobalNPC state, ResonancePlayer rPlayer, ResonanceHit hit) {
			Mark aura = state.slotMarks[0];
			uint classes = (1u << (int)hit.HitClass) | (1u << (int)state.slotClasses[0]);
			ReactionId reaction = aura != hit.Mark ? ReactionCatalog.LookupPair(aura, hit.Mark)
				: state.lastSameMark == hit.Mark && state.sameHits + 1 >= 3 ? ReactionId.ResonantSurge : ReactionId.None;
			if (reaction == ReactionId.None) return false;
			state.ClearSlots();
			int concordClasses = BitOperations.PopCount(classes & ~1u);
			int cd = Math.Max(MinCooldownTicks, ReactionEffects.GearCooldown(rPlayer, hit.HitClass, rPlayer.reactionCooldownTicks) + (reaction == ReactionId.ResonantSurge ? 15 : 0));
			if (hit.HitClass == HitClass.Ranged && hit.IsCrit) cd = Math.Max(MinCooldownTicks, cd - 15);
			if (concordClasses >= 2) cd = Math.Max(MinCooldownTicks, cd - 10);
			state.reactionCooldown = cd;

			int damage = Crescendo.Boost(rPlayer.Player, aura, hit.Mark,
				ComputeReactionDamage(hitNpc, hit, rPlayer, reaction, concordClasses));
			float radiusMult = (hit.HitClass == HitClass.Ranged && hit.IsCrit ? 1.25f : 1f) * ReactionEffects.GearRadius(rPlayer, hit.HitClass);
			ClassFinisher finisher = PickFinisher(hitNpc, state, hit);
			ReactionEffects.TriggerAuthoritative(hitNpc, reaction, hit.HitClass, finisher, concordClasses, hit.Owner, damage, false, radiusMult);
			ReactionEffects.GearOnReaction(hitNpc, state, rPlayer, hit, reaction, damage, radiusMult);
			Crescendo.Advance(hitNpc, rPlayer.Player, reaction, damage);
			stateNpc.netUpdate = true;

			float echo = rPlayer.echoChance;
			if (reaction != ReactionId.ResonantSurge && echo > 0f && !state.EchoPending && Main.rand.NextFloat() < echo)
				state.ScheduleEcho(reaction, hit.HitClass, concordClasses, hit.Owner, damage, EchoDelayTicks);
			return true;
		}

		private static ClassFinisher PickFinisher(NPC npc, ResonanceGlobalNPC state, ResonanceHit hit) => hit.HitClass switch {
			HitClass.Melee when (long)npc.life * 10 <= (long)npc.lifeMax * 4 || state.armorShredTicks > 0 => ClassFinisher.ShatterCleave,
			HitClass.Ranged => ClassFinisher.SalvoConvergence,
			HitClass.Magic => ClassFinisher.ArcaneFeedback,
			HitClass.Summon => ClassFinisher.PackResonance,
			_ => ClassFinisher.None
		};

		public static void TriggerEcho(NPC npc, ReactionId id, HitClass cls, int concord, int owner, int damage) {
			if (CanMark(npc) && id != ReactionId.None)
				ReactionEffects.TriggerAuthoritative(npc, id, cls, ClassFinisher.None, concord, owner, Math.Max(1, damage), true);
		}

		public static int ComputeReactionDamage(NPC npc, ResonanceHit hit, ResonancePlayer rPlayer, ReactionId id, int concordClasses) {
			(int tierBase, int tierCap) = GetProgressionTier();
			float scaled = tierBase + 0.85f * Math.Min(Math.Max(1, hit.Damage), tierCap);
			float mult = rPlayer.reactionDamageMult * ReactionEffects.GearDamageMult(rPlayer, hit, npc, id);
			if (hit.IsCloseMelee) mult *= 1.35f;
			if (hit.IsWhip) mult *= 1.15f;
			if (id == ReactionId.ResonantSurge) mult *= 0.45f;
			if (concordClasses >= 2) mult *= 1.30f;
			if (npc.boss || npc.realLife >= 0) mult *= 0.75f;
			return Math.Max(1, (int)Math.Round(scaled * mult));
		}

		public static (int tierBase, int tierCap) GetProgressionTier() {
			if (NPC.downedMoonlord) return (180, 300);
			if (NPC.downedPlantBoss) return (110, 190);
			if (NPC.downedMechBossAny) return (75, 135);
			if (Main.hardMode) return (48, 90);
			if (NPC.downedBoss2 || NPC.downedBoss3 || DownedBossSystem.downedElderWisp) return (26, 55);
			return (14, 35);
		}

		public static void ApplyRot(NPC npc, int owner, int reactionDamage) {
			if (!CanMark(npc)) return;
			npc.AddBuff(ModContent.BuffType<RotDebuff>(), 300);
			npc.GetGlobalNPC<ResonanceGlobalNPC>().ApplyRotDamage(reactionDamage); npc.netUpdate = true;
		}

		internal static NPC MarkTarget(NPC npc) => (uint)npc.realLife < Main.maxNPCs && Main.npc[npc.realLife].active ? Main.npc[npc.realLife] : npc;
		internal static bool CanMark(NPC npc) => npc != null && npc.active && !npc.friendly
			&& !npc.townNPC && !npc.immortal && !npc.dontTakeDamage && npc.lifeMax > 5;
	}
}
