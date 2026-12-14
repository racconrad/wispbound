using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Items.Weapons.Caverns;

public class MinersLampBlaster : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.DefaultToRangedWeapon(ModContent.ProjectileType<LampPellet>(), AmmoID.Bullet, 52, 10f);
		Item.width = 54;
		Item.height = 34;
		Item.damage = 8;
		Item.knockBack = 2f;
		Item.UseSound = SoundID.Item36;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;
		for (int i = 0; i < 4; i++) {
			Vector2 shot = velocity.RotatedBy((i - 1.5f) * 0.105f);
			Projectile.NewProjectile(source, position, shot, Item.shoot, damage, knockback, player.whoAmI);
		}
		return false;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
			CreateRecipe().AddIngredient<SpiritEssence>(8)
				.AddIngredient(bar, 6).AddTile(TileID.Anvils).Register();
	}
}
