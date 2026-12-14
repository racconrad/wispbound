using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Lanternist
{
	[AutoloadEquip(EquipType.Body)]
	public class LanternistCoat : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 32;
			Item.defense = 7;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 90));
		}

		public override void UpdateEquip(Player player) => player.GetCritChance(DamageClass.Generic) += 5f;

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<SpiritEssence>(12).AddIngredient<WispCore>(6).AddTile(TileID.Anvils).Register();
	}
}
