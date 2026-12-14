using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Wispite
{
	[AutoloadEquip(EquipType.Body)]
	public class WispiteBreastplate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 26;
			Item.defense = 9;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 20);
		}

		public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Melee) += 0.08f;

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(9).AddIngredient(ItemID.MeteoriteBar, 12).AddTile(TileID.Anvils).Register();
	}
}
