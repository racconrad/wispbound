using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class FaeSlippers : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(26, 24);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetJumpState<FaeJump>().Enable();
			player.moveSpeed += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SpiritEssence>(18)
				.AddIngredient(ItemID.Silk, 10)
				.AddTile(TileID.Loom)
				.Register();
		}
	}
}
