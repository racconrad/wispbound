using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mire;

namespace Wispbound.Content.Items.Weapons.Mire;

public class MillwheelRod : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = Item.height = 54;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 14;
		Item.knockBack = 2f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 35;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = Item.sentry = true;
		Item.shoot = ModContent.ProjectileType<MillwheelSentry>();
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		player.FindSentryRestingSpot(type, out int x, out int y, out _);
		int index = Projectile.NewProjectile(source, x, y - MillwheelSentry.Height / 2, 0f, 0f, type, damage, knockback, player.whoAmI);
		if (index < Main.maxProjectiles)
			Main.projectile[index].originalDamage = Item.damage;
		player.UpdateMaxTurrets();
		return false;
	}

	public override void AddRecipes() {
		foreach (int material in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
			CreateRecipe().AddIngredient<SporeGland>(13)
				.AddIngredient(material, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
