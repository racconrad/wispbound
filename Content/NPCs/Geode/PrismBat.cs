using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.Items;

using Wispbound.Content.Items.Weapons.Geode;
namespace Wispbound.Content.NPCs.Geode
{
	public partial class PrismBat : ModNPC
	{
		public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

		public override void SetDefaults() {
			NPC.CloneDefaults(NPCID.CaveBat);
			AIType = NPCID.CaveBat;
			NPC.aiStyle = NPCAIStyleID.Bat;
			NPC.width = 34;
			NPC.height = 28;
			NPC.lifeMax = 45;
			NPC.defense = 3;
			NPC.damage = 22;
			NPC.value = 100f;
			if (Main.hardMode) {
				NPC.lifeMax = 220;
				NPC.damage = 55;
				NPC.defense = 20;
				NPC.value = 400f;
			}
			SpawnModBiomes = [ModContent.GetInstance<GeodeBiome>().Type];
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
			!spawnInfo.PlayerSafe && !spawnInfo.Water && spawnInfo.Player.InModBiome<GeodeBiome>() ? 0.2f : 0f;

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.PrismBat"));
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrismShard>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsHardmode(), ModContent.ItemType<PrismRock>(), 40));
		}

		public override void FindFrame(int frameHeight) {
			NPC.spriteDirection = NPC.direction;
			if (state == StateHang || state == StateTelegraph) {
				NPC.frame.Y = 0;
				return;
			}
			NPC.frameCounter++;
			NPC.frame.Y = (int)(NPC.frameCounter / 6) % 4 * frameHeight;
		}
	}
}
