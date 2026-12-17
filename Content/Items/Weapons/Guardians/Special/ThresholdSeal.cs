using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// The last seal: it takes the cores of all four special guardians.
public class ThresholdSeal : PlaceholderItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.accessory = true;
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 15);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.GetDamage(DamageClass.Generic) += 0.1f;
		player.GetCritChance(DamageClass.Generic) += 5f;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ThresholdCore>().AddIngredient<StormCore>().AddIngredient<WillOWispCore>()
		.AddIngredient<CrystalCore>().AddIngredient(ItemID.HallowedBar, 10).AddTile(TileID.MythrilAnvil).Register();
}
