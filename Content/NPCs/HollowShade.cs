using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs
{
	public partial class HollowShade : ModNPC
	{
		private const int Frames = 4;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = Frames;
		}

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.Ghost);
			NPC.aiStyle = -1;
			AIType = NPCID.None;
			NPC.width = 38;
			NPC.height = 42;
			NPC.lifeMax = 70;
			NPC.damage = 22;
			NPC.defense = 3;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = 180f;
			NPC.knockBackResist = 0.4f;
			NPC.HitSound = SoundID.NPCHit6;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange([
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
				new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.HollowShade"),
			]);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 1, 2));
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			return spawnInfo.Player.ZoneRockLayerHeight && !spawnInfo.PlayerInTown && !spawnInfo.Invasion ? 0.12f : 0f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			NPC.frameCounter++;
			if (NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (Frames * frameHeight);
			}
		}
	}
}
