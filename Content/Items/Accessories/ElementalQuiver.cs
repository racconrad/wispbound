using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Accessories;

public class ElementalQuiver : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 38;
		Item.accessory = true;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<QuiverPlayer>().Wearing = true;

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient<OceanWill>(2)
		.AddIngredient<DesertWill>(2).AddIngredient(ItemID.WoodenArrow, 200)
		.AddRecipeGroup("Wispbound:EvilBar", 10).AddTile(TileID.Anvils).Register();
}

// Every arrow leaves the bow as an elemental one: forest, then ocean, then desert.
public class QuiverPlayer : ModPlayer
{
	public bool Wearing;
	private int shots;

	public override void ResetEffects() => Wearing = false;

	public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
		if (!Wearing || item.useAmmo != AmmoID.Arrow) return;
		type = (shots++ % 3) switch {
			0 => ModContent.ProjectileType<ForestArrow>(),
			1 => ModContent.ProjectileType<OceanArrow>(),
			_ => ModContent.ProjectileType<DesertArrow>()
		};
	}
}
