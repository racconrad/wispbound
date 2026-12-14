using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

public class DevilLash : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.DefaultToWhip(ModContent.ProjectileType<DevilLashWhip>(), 20, 2f, 4f, 30);
		Item.width = 36;
		Item.height = 32;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool MeleePrefix() => true;

	public override void AddRecipes() => CreateRecipe().AddIngredient<DesertWill>(2).AddIngredient(ItemID.Cactus, 50)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 8)
		.AddTile(TileID.Anvils).Register();
}
