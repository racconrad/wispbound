using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		private const float BaseRadius = 192f;

		public static void TriggerAuthoritative(NPC npc, ReactionId id, HitClass triggerClass,
			ClassFinisher finisher, int concordClasses, int owner, int damage, bool isEcho, float radiusMult = 1f) {
			if (id == ReactionId.None || !Valid(npc) || owner < 0 || owner >= Main.maxPlayers)
				return;
			Player player = Main.player[owner];
			if (!player.active || player.dead) return;

			Color color = ReactionCatalog.ColorFor(id);
			int tier = Math.Max(1, (int)Resonance.MarkTarget(npc).GetGlobalNPC<ResonanceGlobalNPC>().tier);
			int[] chainTargets = Array.Empty<int>();
			ExecuteReaction(npc, id, owner, damage, color, radiusMult, ref chainTargets);
			Taint(npc, id, radiusMult);
			ExecuteFinisher(npc, finisher, owner, damage, color, radiusMult);

			AccessoriesOnReaction(npc, npc.GetGlobalNPC<ResonanceGlobalNPC>(), player.GetModPlayer<ResonancePlayer>(),
				id, triggerClass, concordClasses, owner, damage, isEcho);

			if (Main.netMode == NetmodeID.Server)
				ResonanceNet.BroadcastReactionVisual(npc, id, triggerClass, finisher, concordClasses, owner, color, chainTargets, tier);
			else {
				Celebrate(npc, id, finisher, color, concordClasses, owner, chainTargets, tier);
				ApplyClientRewards(player, id, triggerClass, finisher, npc.Center);
			}
		}

		private static void ExecuteReaction(NPC npc, ReactionId id, int owner, int damage, Color color,
			float rMult, ref int[] chainTargets) {
			int poison = Main.hardMode ? BuffID.Venom : BuffID.Poisoned;
			switch (id) {
				case ReactionId.BloomSpirit: Burst(npc, owner, (int)(damage * 0.45f), color, 3, 1); break;
				case ReactionId.PhantomPrism: Burst(npc, owner, damage, color, 4, 0); break;
				case ReactionId.GhostLightning: Storm(npc, owner, (int)(damage * 0.9f), color, 3, rMult); break;
				case ReactionId.SoulRend: Strike(npc, owner, (int)(damage * 1.35f)); break;
				case ReactionId.SporeShatter: Area(npc, owner, (int)(damage * 1.15f), poison, false, rMult); break;
				case ReactionId.OvergrowthBurst: Area(npc, owner, damage, 0, true, rMult); break;
				case ReactionId.Rot: Resonance.ApplyRot(npc, owner, damage); break;
				case ReactionId.PrismStorm: chainTargets = Chain(npc, owner, damage, 4, 0.9f, rMult); break;
				case ReactionId.GravityCollapse: PullArea(npc, owner, (int)(damage * 0.75f), 10, 240, rMult); break;
				case ReactionId.Maelstrom: Vortex(npc, owner, (int)(damage * 0.35f), color); break;
				case ReactionId.ResonantSurge: Area(npc, owner, damage, 0, false, rMult * 0.7f); RefreshNearbyMarks(npc.Center, BaseRadius * rMult, 90); break;
			}
		}

		private static void ExecuteFinisher(NPC npc, ClassFinisher finisher, int owner, int damage, Color color, float rMult) {
			if (finisher == ClassFinisher.ShatterCleave) { Area(npc, owner, (int)(damage * 0.9f), 0, false, rMult * 0.85f); ApplyShred(npc, 10, 240); }
			else if (finisher == ClassFinisher.SalvoConvergence) Salvo(Main.player[owner], npc, owner, Math.Max(1, (int)(damage * 0.55f)), color);
			else if (finisher == ClassFinisher.ArcaneFeedback) RefreshNearbyMarks(npc.Center, BaseRadius * rMult, 90);
			else if (finisher == ClassFinisher.PackResonance) PackStrikes(npc, owner, Math.Max(1, (int)(damage * 0.35f)), color);
		}

		internal static void ApplyClientRewards(Player player, ReactionId id, HitClass triggerClass, ClassFinisher finisher, Vector2 origin = default) {
			if (Main.netMode == NetmodeID.Server || player.whoAmI != Main.myPlayer) return;
			ResonancePlayer rp = player.GetModPlayer<ResonancePlayer>();
			int manaGain = triggerClass == HitClass.Magic ? 8 : 0;
			if (id == ReactionId.SoulRend) { manaGain += 12; TryHeal(player, ref rp.SoulRendHealCooldown, 4, 60); }
			if (finisher == ClassFinisher.ArcaneFeedback) manaGain += 12;
			GearClientRewards(player, rp, id, triggerClass, ref manaGain);
			if (rp.healOnReaction > 0) TryHeal(player, ref rp.healReactionCooldown, rp.healOnReaction, 30);
			ClientAccessoryRewards(player, rp, id, origin == default ? player.Center : origin);
			if (manaGain > 0) {
				player.statMana = Math.Min(player.statManaMax2, player.statMana + manaGain);
				player.ManaEffect(manaGain);
			}
		}

		private static void TryHeal(Player p, ref int cd, int amount, int setCd) {
			if (cd > 0 || amount <= 0) return;
			p.Heal(amount);
			cd = setCd;
		}

		private static bool Valid(NPC npc) => npc != null && npc.active && !npc.friendly
			&& !npc.townNPC && !npc.immortal && !npc.dontTakeDamage && npc.CanBeChasedBy();

		private static bool Nearby(NPC npc, Vector2 center, float rMult) {
			float r = BaseRadius * rMult;
			return Valid(npc) && Vector2.DistanceSquared(npc.Center, center) <= r * r;
		}

		internal static void Strike(NPC npc, int owner, int damage) {
			if (!Valid(npc)) return;
			int dir = owner >= 0 && owner < Main.maxPlayers && npc.Center.X < Main.player[owner].Center.X ? -1 : 1;
			npc.PlayerInteraction(owner);
			npc.SimpleStrikeNPC(Math.Max(1, damage), dir, false, 0f, DamageClass.Generic, noPlayerInteraction: true);
		}
	}
}
