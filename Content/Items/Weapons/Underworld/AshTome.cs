using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.Items.Weapons.Underworld;

public class AshTome : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.width = 32;
		Item.height = 36;
		Item.damage = 20;
		Item.mana = 11;
		Item.knockBack = 2f;
		Item.DamageType = DamageClass.Magic;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 28;
		Item.UseSound = SoundID.Item20;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<AshMote>();
		Item.shootSpeed = 7f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI) return false;
		int excess = player.ownedProjectileCounts[type] - 9;
		while (excess-- > 0) {
			Projectile oldest = null;
			foreach (Projectile ash in Main.ActiveProjectiles)
				if (ash.owner == player.whoAmI && ash.type == type && (oldest == null || ash.ai[1] > oldest.ai[1]))
					oldest = ash;
			oldest?.Kill();
		}
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.22f) * (1f + i * 0.13f),
				type, damage, knockback, player.whoAmI);
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Book)
		.AddIngredient(ItemID.HellstoneBar, 10).AddTile(TileID.Anvils).Register();
}
