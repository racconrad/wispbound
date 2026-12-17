using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

public class CrystalShield : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.statDefense += 6;
		player.endurance += 0.05f;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<CrystalCore>().AddIngredient(ItemID.SoulofMight, 12).AddIngredient(ItemID.HallowedBar, 10)
		.AddTile(TileID.MythrilAnvil).Register();
}
