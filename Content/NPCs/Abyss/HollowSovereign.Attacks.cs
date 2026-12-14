using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Abyss
{
	public partial class HollowSovereign
	{
		private void SpawnPieces() {
			int[] types = [
				ModContent.NPCType<SovereignHelmet>(), ModContent.NPCType<SovereignShoulderL>(),
				ModContent.NPCType<SovereignShoulderR>(), ModContent.NPCType<SovereignSkirt>(),
				ModContent.NPCType<SovereignSword>(), ModContent.NPCType<SovereignGauntlet>(),
			];
			foreach (int type in types) {
				NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, 0, NPC.whoAmI);
			}
		}

		private const int PieceCount = 6;

		private void CountPieces() {
			piecesWhole = limbsWhole = 0;
			handAlive = swordAlive = headAlive = shouldersAlive = false;
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.ModNPC is not SovereignPiece piece || (int)other.ai[0] != NPC.whoAmI) {
					continue;
				}
				// The helmet never leaves: it keeps its gaze even once beaten.
				headAlive |= piece.Kind == PieceKind.Helmet;
				if (piece.Spent) {
					continue;
				}
				piecesWhole++;
				if (piece.Kind != PieceKind.Helmet) {
					limbsWhole++;
				}
				switch (piece.Kind) {
					case PieceKind.Gauntlet: handAlive = true; handPos = other.Center; break;
					case PieceKind.Sword: swordAlive = true; swordPos = other.Center; break;
					case PieceKind.ShoulderL or PieceKind.ShoulderR: shouldersAlive = true; break;
				}
			}
		}

		// Starts the next step of the dance. The stage only changes here, so the music of the fight never skips a beat.
		private void Begin(int counter, Player player) {
			int stage = SovereignRules.Stage(NPC.life, NPC.lifeMax, PieceCount - piecesWhole);
			NPC.ai[0] = stage >= 1 ? 1f : 0f;
			NPC.ai[1] = counter;
			NPC.ai[2] = 0f;
			NPC.ai[3] = stage;
			// With only the chest and head left, the dance gives way to the last stand.
			step = limbsWhole == 0
				? SovereignRules.LastStand(counter)
				: SovereignRules.Resolve(SovereignRules.At(stage, counter), handAlive, swordAlive, headAlive, shouldersAlive);
			markHand = markSword = markBody = player.Center;
			NPC.netUpdate = true;
		}

		// With a limb broken the chest throws the move itself: the floor splits under the player and rubble falls.
		private void CoreMove(Player player) {
			if (limbsWhole == 0) {
				Nova(player);
				return;
			}
			if (Timer != (int)(step.Ticks * 0.35f) && Timer != (int)(step.Ticks * 0.7f)) {
				return;
			}
			SovereignFx.Cue(NPC.Center, 140f);
			SovereignAttacks.Hunt(NPC, player.Center, 50);
			SovereignAttacks.Rubble(NPC, player.Center, 3 + 2 * Stage);
		}

		// Last stand: the floor erupts three times under the player, with bursts of crystals and rubble in between.
		private void Nova(Player player) {
			int n = step.Ticks;
			if (Timer % 3 == 0) {
				SovereignSignature.Ring(NPC.Center, 2.5f);
			}
			for (int wave = 0; wave < 3; wave++) {
				if (Timer != (int)(n * (0.18f + 0.22f * wave))) {
					continue;
				}
				SovereignFx.Cue(NPC.Center, 180f);
				SovereignAttacks.Hunt(NPC, player.Center, 55);
				Recoil(new Vector2(0f, -4f));
			}
			if (Timer == (int)(n * 0.32f) || Timer == (int)(n * 0.74f)) {
				SovereignAttacks.Fan(NPC, NPC.Center, NPC.Center + Vector2.UnitX * 100f, 10, MathHelper.Pi * 0.95f, 6.5f);
			}
			if (Timer == (int)(n * 0.5f)) {
				SovereignAttacks.Rubble(NPC, player.Center, 6);
			}
		}
	}
}
