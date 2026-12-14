using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

public class TideStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.DefaultToStaff(ModContent.ProjectileType<TideBubble>(), 7f, 30, 12);
		Item.width = Item.height = 40;
		Item.SetWeaponValues(28, 3f);
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
		Item.UseSound = SoundID.Item8;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<OceanWill>(2).AddIngredient(ItemID.Coral, 15)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 8)
		.AddTile(TileID.Anvils).Register();
}
