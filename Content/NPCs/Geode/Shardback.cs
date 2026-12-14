using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Placeable;

namespace Wispbound.Content.NPCs.Geode
{
	public partial class Shardback : ModNPC
	{
		private const int BaseDamage = 24;

		public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.Zombie);
			AIType = NPCID.Zombie;
			NPC.aiStyle = NPCAIStyleID.Fighter;
			NPC.width = 46;
			NPC.height = 28;
			NPC.lifeMax = 90;
			NPC.defense = 8;
			NPC.damage = BaseDamage;
			NPC.value = 220f;
			NPC.knockBackResist = 0.4f;
			SpawnModBiomes = [ModContent.GetInstance<GeodeBiome>().Type];
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
			!spawnInfo.PlayerSafe && !spawnInfo.Water && spawnInfo.Player.InModBiome<GeodeBiome>() ? 0.16f : 0f;

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.Shardback"));
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrismShard>(), 1, 2, 4));
			npcLoot.Add(new CommonDrop(ItemID.Amethyst, 10, 1, 3, 3));
		}

		// Frame 2 is the rolled ball, so the walk steps around it.
		private static readonly int[] WalkFrames = [0, 1, 3, 1];

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			if (state == StateRoll || state == StateCurl) {
				NPC.frame.Y = frameHeight * 2;
				return;
			}
			if (state == StateDizzy) {
				NPC.frame.Y = 0;
				return;
			}
			NPC.frameCounter += Math.Abs(NPC.velocity.X) * 0.6f;
			NPC.frame.Y = WalkFrames[(int)(NPC.frameCounter / 6) % WalkFrames.Length] * frameHeight;
		}
	}
}
