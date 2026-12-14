using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Forest;

namespace Wispbound.Content.Items.Weapons.Forest;

public class StrayingSickle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 44;
		Item.damage = 15;
		Item.knockBack = 5f;
		Item.DamageType = DamageClass.Melee;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 23;
		Item.autoReuse = true;
		Item.noMelee = Item.noUseGraphic = true;
		Item.UseSound = SoundID.Item1;
		Item.shoot = ModContent.ProjectileType<StrayingSwing>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 55);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (player.whoAmI == Main.myPlayer) {
			Vector2 grip = player.MountedCenter;
			float aim = velocity.SafeNormalize(new Vector2(player.direction, 0)).ToRotation();
			float swing = System.Math.Max(4, player.itemAnimationMax) * player.direction;
			Projectile.NewProjectile(source, grip, Vector2.Zero, type, damage, knockback, player.whoAmI, aim, swing);
			Projectile.NewProjectile(source, grip, Vector2.Zero, type, damage, knockback, player.whoAmI, aim, swing, -60);
		}
		return false;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient<SpiritEssence>(8).AddIngredient(bar, 6)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
