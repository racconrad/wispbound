using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Items
{
	public class AbyssalBeacon : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 30;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Orange;
			Item.useTime = Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.consumable = true;
		}

		public override bool CanUseItem(Player player) => player.InModBiome<HollowDeepBiome>() &&
			!NPC.AnyNPCs(ModContent.NPCType<HollowSovereign>());

		public override bool? UseItem(Player player) {
			if (!CanUseItem(player))
				return false;
			if (player.whoAmI == Main.myPlayer) {
				int boss = ModContent.NPCType<HollowSovereign>();
				if (Main.netMode == NetmodeID.MultiplayerClient)
					NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: boss);
				else
					NPC.SpawnOnPlayer(player.whoAmI, boss);
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<VoidEssence>(8).AddIngredient(ItemID.Granite, 12)
				.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 4).AddTile(TileID.Anvils).Register();
		}
	}
}
