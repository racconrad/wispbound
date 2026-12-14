using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Eternia;

// Coffers that gather Etherian Mana by themselves during the Old One's Army.
public class ManaCoffer : ModItem
{
	internal const int Medals = 15;

	public override void SetDefaults() {
		Item.DefaultToPlaceableTile(ModContent.TileType<ManaCofferTile>());
		Item.rare = ItemRarityID.LightRed;
	}

	// Once the army is beaten the Tavernkeep's shop can be full, so the same medals also craft it.
	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.DefenderMedal, Medals)
		.AddTile(TileID.WorkBenches)
		.AddCondition(Condition.DownedOldOnesArmyT3)
		.Register();
}

public class EternalManaCoffer : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToPlaceableTile(ModContent.TileType<EternalManaCofferTile>());
		Item.rare = ItemRarityID.Yellow;
	}
}
