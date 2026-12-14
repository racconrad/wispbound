using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.Items.Weapons.Ocean;

public class TideLadle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 38;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 22;
		Item.knockBack = 3.5f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Splash;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<TideFlood>();
		Item.shootSpeed = 9.5f;
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 45));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Coral, 12).AddTile(TileID.Anvils).Register();
}
