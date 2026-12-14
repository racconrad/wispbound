using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.Items.Weapons.Underworld;

public class TriMawFlamer : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = 46;
		Item.height = 26;
		Item.damage = 10;
		Item.knockBack = 1.5f;
		Item.DamageType = DamageClass.Ranged;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 22;
		Item.UseSound = SoundID.Item34;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Gel;
		Item.shoot = ModContent.ProjectileType<TriMawFlame>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI)
			for (int lane = -1; lane <= 1; lane++)
				Projectile.NewProjectile(source, position, velocity.RotatedBy(lane * 0.17f), Item.shoot,
					damage, knockback, player.whoAmI, lane + 1);
		return false;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.HellstoneBar, 12).AddTile(TileID.Anvils).Register();
}
