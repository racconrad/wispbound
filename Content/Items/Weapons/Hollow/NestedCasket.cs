using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hollow;

namespace Wispbound.Content.Items.Weapons.Hollow;

public class NestedCasket : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 34;
		Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 12;
		Item.knockBack = 2f;
		Item.mana = 12;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = Item.sentry = true;
		Item.shoot = ModContent.ProjectileType<CasketSentry>();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		player.FindSentryRestingSpot(type, out int x, out int y, out _);
		int index = Projectile.NewProjectile(source, x, y - 18, 0f, 0f, type, damage, knockback, player.whoAmI);
		if (index < Main.maxProjectiles)
			Main.projectile[index].originalDamage = Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<VoidEssence>(14)
		.AddIngredient(ItemID.HellstoneBar, 8).AddTile(TileID.Anvils).Register();
}
