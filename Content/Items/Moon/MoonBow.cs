using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Items.Moon;

// Every fifth shot also calls a rain of light on the cursor.
public class MoonBow : ModItem
{
	private const int Drops = 6;
	private int shots;

	protected virtual int Every => 5;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 56;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 48;
		Item.knockBack = 3f;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 22;
		Item.autoReuse = true;
		Item.noMelee = true;
		Item.UseSound = SoundID.Item5;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ProjectileID.WoodenArrowFriendly;
		Item.shootSpeed = 11f;
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		if (++shots % Every == 0) Special(player, source, velocity, damage, knockback);
		return true;
	}

	protected virtual void Special(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 velocity, int damage, float knockback) {
		Vector2 mark = Main.MouseWorld;
		for (int i = 0; i < Drops; i++) {
			Vector2 from = mark + new Vector2(Main.rand.NextFloat(-90f, 90f), -520f - i * 40f);
			Projectile.NewProjectile(source, from, (mark - from).SafeNormalize(Vector2.UnitY) * 15f,
				ModContent.ProjectileType<MoonRainProj>(), damage / 2, knockback, player.whoAmI, mark.Y);
		}
	}
}
