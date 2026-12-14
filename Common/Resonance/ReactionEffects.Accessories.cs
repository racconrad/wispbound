using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		internal static void AccessoriesOnReaction(NPC npc, ResonanceGlobalNPC state, ResonancePlayer rp,
			ReactionId id, HitClass triggerClass, int concordClasses, int owner, int damage, bool isEcho) {
			Player player = Main.player[owner];
			if (!player.active || player.dead) return;

			if (rp.resonancePrismEquipped && !isEcho && rp.prismRefractCd <= 0) {
				rp.prismRefractCd = 120;
				RefractPrismBeams(npc, owner, Math.Max(1, (int)(damage * 0.35f)));
			}

			if (rp.echoCoreEquipped && rp.echoCoreCd <= 0) {
				bool trigger = isEcho || ++rp.echoReactionCount >= 3;
				if (trigger) {
					rp.echoReactionCount = 0;
					rp.echoCoreCd = 180;
					SpawnEchoSingularity(npc, owner, Math.Max(1, (int)(damage * 0.35f)));
				}
			}

			if (rp.prismaticCatalystEquipped && !isEcho && rp.catalystCd <= 0 && id != ReactionId.ResonantSurge) {
				if (++rp.catalystCharges >= 3) {
					rp.catalystCharges = 0;
					rp.catalystCd = 240;
					FirePrismaticNova(npc, state, id, triggerClass, concordClasses, owner, damage);
				}
			}
		}

		private static void RefractPrismBeams(NPC origin, int owner, int beamDamage) {
			const float maxRangeSq = 256f * 256f;
			int hits = 0;
			Color shardColor = Resonance.ColorFor(Mark.Shard);
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI == origin.whoAmI || !Valid(other)) continue;
				if (Vector2.DistanceSquared(other.Center, origin.Center) > maxRangeSq) continue;
				Strike(other, owner, beamDamage);
				other.GetGlobalNPC<ResonanceGlobalNPC>().SetMark(Mark.Shard, HitClass.None, Resonance.MarkDurationTicks, owner);
				other.netUpdate = true;
				if (!Main.dedServ)
					ResonanceVisualSystem.AddArc(origin.Center, other.Center, shardColor);
				if (++hits >= 3) break;
			}
			if (hits > 0 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.25f, Volume = 0.55f }, origin.Center);
		}

		private static void SpawnEchoSingularity(NPC origin, int owner, int popDamage) {
			Projectile.NewProjectile(origin.GetSource_FromThis(), origin.Center, Vector2.Zero,
				ModContent.ProjectileType<EchoSingularity>(), popDamage, 0f, owner);
		}

		private static void FirePrismaticNova(NPC origin, ResonanceGlobalNPC state, ReactionId id,
			HitClass triggerClass, int concordClasses, int owner, int damage) {
			const float radiusSq = 224f * 224f;
			int novaDamage = Math.Max(1, (int)(damage * 0.55f));
			foreach (NPC other in Main.ActiveNPCs) {
				if (!Valid(other) || Vector2.DistanceSquared(other.Center, origin.Center) > radiusSq) continue;
				if (other.whoAmI != origin.whoAmI) Strike(other, owner, novaDamage);
				ResonanceGlobalNPC rg = other.GetGlobalNPC<ResonanceGlobalNPC>();
				rg.SetMark(Mark.Static, triggerClass, Resonance.MarkDurationTicks, owner);
				other.netUpdate = true;
			}
			state.reactionCooldown = 0;
			if (!state.EchoPending)
				state.ScheduleEcho(id, triggerClass, concordClasses, owner, damage, Resonance.EchoDelayTicks);
			origin.netUpdate = true;

			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.35f, Volume = 0.7f }, origin.Center);
				ResonanceVisualSystem.AddRing(origin.Center, Color.White, 224f, concord: true);
			}
		}

		internal static void ClientAccessoryRewards(Player player, ResonancePlayer rp, ReactionId id, Vector2 origin) {
			if (rp.voidHeartEquipped && rp.voidHeartSiphonCd <= 0) {
				rp.voidHeartSiphonCd = 150;
				player.Heal(8);
				if (rp.hollowCharges < 3) rp.hollowCharges++;
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.3f, Volume = 0.45f }, player.Center);
					ResonanceVisualSystem.AddArc(origin, player.Center, Resonance.ColorFor(Mark.Void));
				}
			}

			if (InvolvesStatic(id))
				player.GetModPlayer<Systems.Sky.IriyPlayer>().OnStaticReaction();
		}

		private static bool InvolvesStatic(ReactionId id) => id is ReactionId.GhostLightning or ReactionId.OvergrowthBurst
			or ReactionId.PrismStorm or ReactionId.Maelstrom;
	}
}
