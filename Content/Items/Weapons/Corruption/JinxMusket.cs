using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Corruption;

namespace Wispbound.Content.Items.Weapons.Corruption;

public class JinxMusket : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 48;
		Item.height = 20;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 30;
		Item.knockBack = 4.5f;
		Item.useTime = Item.useAnimation = 32;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item11;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Bullet;
		Item.shoot = ModContent.ProjectileType<JinxSlug>();
		Item.shootSpeed = 14f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<JinxSlug>();

	public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.ShadowScale, 6).AddTile(TileID.Anvils).Register();
}
