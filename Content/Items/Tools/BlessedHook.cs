using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Tools;

public class BlessedHook : ModItem
{
	public override void SetDefaults() {
		Item.CloneDefaults(ItemID.AmethystHook);
		Item.shoot = ModContent.ProjectileType<BlessedHookHead>();
		Item.shootSpeed = 18f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 2);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<BlessedLight>(18).AddIngredient<ThresholdCore>().AddIngredient(ItemID.Chain, 15)
		.AddTile(TileID.Anvils).Register();
}
