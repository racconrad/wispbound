using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mire;

namespace Wispbound.Content.Items.Weapons.Mire;

// Pours fog from the body toward the aim; every third pour also breathes a fan of poison spores.
public class FogPitcher : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;
	private int pours;

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 15;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.shootSpeed = 9f;
		Item.UseSound = SoundID.Item21;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<FogBank>();
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (player.whoAmI != Main.myPlayer)
			return false;

		Projectile oldest = null;
		int count = 0;
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner != player.whoAmI || shot.type != type)
				continue;
			count++;
			if (oldest == null || shot.timeLeft < oldest.timeLeft)
				oldest = shot;
		}
		if (count >= 3)
			oldest.Kill();

		Projectile.NewProjectile(source, player.Center, velocity, type, damage, knockback, player.whoAmI);
		if (++pours % 3 == 0)
			for (int i = -2; i <= 2; i++)
				Projectile.NewProjectile(source, player.Center, velocity.RotatedBy(i * 0.18f) * 0.8f, ModContent.ProjectileType<FogGust>(),
					(int)(damage * 0.6f), knockback, player.whoAmI);
		return false;
	}

	public override void AddRecipes() {
		foreach (int material in new[] { ItemID.ShadowScale, ItemID.TissueSample }) {
			CreateRecipe().AddIngredient<SporeGland>(14)
				.AddIngredient(material, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
