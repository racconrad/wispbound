using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.Items;

namespace Wispbound.Content.NPCs.Storm
{
	public partial class GaleWisp : ModNPC
	{
		public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

		public override void SetDefaults() {
			NPC.width = 28;
			NPC.height = 30;
			NPC.lifeMax = 40;
			NPC.defense = 2;
			NPC.damage = 20;
			NPC.value = Item.buyPrice(silver: 1);
			NPC.knockBackResist = 0.4f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
			SpawnModBiomes = [ModContent.GetInstance<StormBiome>().Type];
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

		public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
			!spawnInfo.PlayerSafe && !spawnInfo.Water && spawnInfo.Player.InModBiome<StormBiome>() ? 0.16f : 0f;

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.Wispbound.Bestiary.GaleWisp"));
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 1, 1, 3));
		}

		public override void FindFrame(int frameHeight) {
			NPC.frameCounter = (NPC.frameCounter + (state == StateTelegraph ? 2 : 1)) % 24;
			NPC.frame.Y = (int)(NPC.frameCounter / 6) * frameHeight;
		}
	}
}
