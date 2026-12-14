using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Geode;

namespace Wispbound.Content.Items.Weapons.Geode;

// A rock thrown by hand. Copies of the sling it replaced load as this.
[LegacyName("PrismSling")]
public class PrismRock : ModItem, IMarkSource
{
	private const int ThrowsPerPrism = 4;
	private int throws;

	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 28;
		Item.knockBack = 2.5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.noMelee = Item.noUseGraphic = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<PrismPebble>();
		Item.shootSpeed = 13f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (++throws % ThrowsPerPrism != 0)
			return true;
		Projectile.NewProjectile(source, position, velocity * 1.1f, ModContent.ProjectileType<SlingPrism>(), damage, knockback,
			player.whoAmI);
		return false;
	}
}
