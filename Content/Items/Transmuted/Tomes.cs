using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

public class EmberWand : TransmutedItem
{
	public override void SetDefaults() {
		Reshape(ItemID.WandofSparking, 55);
		Item.mana = 6;
		Item.shoot = ModContent.ProjectileType<EmberSparkProj>();
		Item.shootSpeed = 11f;
		Item.autoReuse = true;
	}
}

public class TideTome : TransmutedItem
{
	protected override int Origin => ItemID.WaterBolt;
	protected override Color Tint => new(150, 230, 255);

	public override void SetDefaults() {
		Reshape(Origin, 58);
		Item.mana = 10;
		Item.shoot = ModContent.ProjectileType<TideOrbProj>();
		Item.shootSpeed = 10f;
		Item.autoReuse = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		new RingParticle(position + velocity.SafeNormalize(Vector2.UnitX) * 22f, new Color(70, 180, 235), 4f, 30f, 16).Emit();
		return true;
	}
}

public class EclipseGrimoire : TransmutedItem
{
	protected override int Origin => ItemID.DemonScythe;
	protected override Color Tint => new(190, 130, 255);

	public override void SetDefaults() {
		Reshape(Origin, 72, ItemRarityID.Lime);
		Item.mana = 16;
		Item.useTime = Item.useAnimation = 34;
		Item.shoot = ModContent.ProjectileType<OrbitScytheProj>();
		Item.autoReuse = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		new RingParticle(player.Center, new Color(160, 70, 245), 20f, 90f, 24, darkCore: true).Emit();
		for (int i = 0; i < 3; i++)
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, i * MathHelper.TwoPi / 3f);
		return false;
	}
}

public class MoonVane : TransmutedItem
{
	protected override int Origin => ItemID.WeatherPain;
	protected override Color Tint => new(190, 235, 255);

	public override void SetDefaults() {
		Reshape(Origin, 58, ItemRarityID.Lime);
		Item.mana = 16;
		Item.useTime = Item.useAnimation = 40;
		Item.shoot = ModContent.ProjectileType<VaneTornadoProj>();
		Item.shootSpeed = 6f;
		Item.autoReuse = true;
	}
}
