using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Items.Sky
{
	// The Crystal Egg. The class keeps its old name so the ones already in a save survive.
	public class ChoralFeather : ModItem
	{
		// shortcut: the game's Gelatin Crystal, until the egg has its own art.

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.LightRed;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.consumable = false;
		}

        public override bool CanUseItem(Player player) => IriyAltar.CanSummon(player);

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) IriySummonNet.Request(player);
            return true;
        }

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.SoulofFlight, 10)
				.AddIngredient(ItemID.SoulofLight, 8)
				.AddIngredient(ItemID.SoulofNight, 8)
				.AddIngredient(ItemID.CrystalShard, 12)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
