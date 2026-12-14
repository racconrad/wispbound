using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs.Storm
{
	public partial class StormManta : ModNPC
	{
		public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

		public override void SetDefaults() {
			NPC.width = 52;
			NPC.height = 30;
			NPC.lifeMax = 75;
			NPC.defense = 5;
			NPC.damage = 26;
			NPC.value = Item.buyPrice(silver: 3);
			NPC.knockBackResist = 0.3f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
			SpawnModBiomes = [ModContent.GetInstance<StormBiome>().Type];
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
			!spawnInfo.PlayerSafe && !spawnInfo.Water && spawnInfo.Player.InModBiome<StormBiome>() ? 0.1f : 0f;

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.StormManta"));
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 1, 1, 3));
		}

		public override void FindFrame(int frameHeight) {
			NPC.frameCounter = (NPC.frameCounter + (state == StateStrafe ? 2 : 1)) % 32;
			NPC.frame.Y = (int)(NPC.frameCounter / 8) * frameHeight;
		}
	}
}
