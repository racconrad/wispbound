using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

public class StormWings : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 8);
		// The worn pair still borrows the game's angel wings; only the icon is drawn.
		Item.wingSlot = ArmorIDs.Wing.AngelWings;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<StormCore>().AddIngredient(ItemID.SoulofFlight, 20).AddIngredient(ItemID.HallowedBar, 10)
		.AddTile(TileID.MythrilAnvil).Register();
}
