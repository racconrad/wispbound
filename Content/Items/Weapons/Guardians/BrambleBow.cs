using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

// Every arrow becomes a thorn seed that takes root where it lands.
public class BrambleBow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.DefaultToBow(24, 10f, true);
		Item.width = 24;
		Item.height = 40;
		Item.SetWeaponValues(19, 2f);
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<ThornSeed>();

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient(ItemID.Wood, 50)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 8)
		.AddTile(TileID.Anvils).Register();
}
