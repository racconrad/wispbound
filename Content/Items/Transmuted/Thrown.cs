using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

// Throws a fan and waits for all of it to come back.
public abstract class FanThrown : TransmutedItem
{
	protected abstract int Count { get; }

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		for (int i = 0; i < Count; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy((i - (Count - 1) / 2f) * 0.3f), type, damage, knockback,
				player.whoAmI);
		return false;
	}
}

public class StarBoomerang : FanThrown
{
	protected override int Count => 2;

	public override void SetDefaults() {
		Reshape(ItemID.EnchantedBoomerang, 45);
		Item.shoot = ModContent.ProjectileType<StarBoomerangProj>();
		Item.shootSpeed = 13f;
	}
}

public class BloomChakram : FanThrown
{
	protected override int Origin => ItemID.ThornChakram;
	protected override Color Tint => new(160, 255, 150);
	protected override int Count => 3;

	public override void SetDefaults() {
		Reshape(Origin, 70, ItemRarityID.Lime);
		Item.shoot = ModContent.ProjectileType<BloomChakramProj>();
		Item.shootSpeed = 14f;
	}
}

public class BlackMoonFlail : TransmutedItem
{
	protected override int Origin => ItemID.BallOHurt;
	protected override Color Tint => new(170, 120, 255);

	public override void SetDefaults() {
		Reshape(Origin, 80, ItemRarityID.Lime);
		Item.shoot = ModContent.ProjectileType<BlackMoonFlailProj>();
		Item.shootSpeed = 16f;
	}
}
