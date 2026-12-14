using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

// Every third swing lets loose a water serpent.
public class SurgeBlade : ModItem, IMarkSource
{
	private int swings;

	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Melee;
		Item.SetWeaponValues(27, 5f);
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<SurgeSerpent>();
		Item.shootSpeed = 8f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
		Item.UseSound = SoundID.Item1;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) => ++swings % 3 == 0;

	public override void AddRecipes() => CreateRecipe().AddIngredient<OceanWill>(2).AddIngredient(ItemID.Coral, 15)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 8)
		.AddTile(TileID.Anvils).Register();
}
