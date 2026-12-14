using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.Items.Weapons.Crimson;

public class UpirSaber : ModItem, IMarkSource
{
	private bool bone;
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = Item.height = 52;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 28;
		Item.knockBack = 5f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.noMelee = Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<UpirSwing>();
		Item.shootSpeed = 1f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	// The crimson sabre cuts down, then the bone one cuts back up.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		player.ChangeDir(velocity.X >= 0f ? 1 : -1);
		Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI,
			velocity.ToRotation(), player.itemAnimationMax * player.direction, bone ? 1f : 0f);
		bone = !bone;
		return false;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.CrimtaneBar, 10).AddTile(TileID.Anvils).Register();
}
