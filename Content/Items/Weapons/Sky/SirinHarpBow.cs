using Wispbound.Content.Items.Sky;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Weapons.Sky;

public class SirinHarpBow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 48;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 54;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<DirgeArrow>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<DirgeArrow>();

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient<ChoralPlume>(10)
		.AddIngredient(ItemID.Feather, 12)
		.AddIngredient(ItemID.SunplateBlock, 10)
		.AddTile(TileID.Anvils)
		.Register();
}
