using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Lanternist
{
	[AutoloadEquip(EquipType.Legs)]
	public class LanternistBoots : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 18;
			Item.defense = 5;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 70));
		}

		public override void UpdateEquip(Player player) => player.moveSpeed += 0.08f;

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<SpiritEssence>(10).AddIngredient<WispCore>(5).AddTile(TileID.Anvils).Register();
	}
}
