using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

public class BloodMoonBow : TransmutedItem
{
	protected override int Origin => ItemID.MoltenFury;
	protected override Color Tint => new(255, 110, 100);

	public override void SetDefaults() {
		Reshape(Origin, 72, ItemRarityID.Lime);
		Item.shootSpeed = 17f;
		Item.autoReuse = true;
	}

	// Every arrow leaves the string as a pair of red meteors.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		for (int i = -1; i <= 1; i += 2)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.05f), ModContent.ProjectileType<BloodMeteorProj>(),
				damage * 7 / 10, knockback, player.whoAmI);
		new RingParticle(position + velocity.SafeNormalize(Vector2.UnitX) * 20f, BloodMeteorProj.Crimson, 4f, 26f, 14).Emit();
		return false;
	}
}

public class BloodBoomstick : TransmutedItem
{
	private const int Pellets = 6;

	protected override int Origin => ItemID.Boomstick;
	protected override Color Tint => new(255, 130, 90);

	public override void SetDefaults() {
		Reshape(Origin, 40, ItemRarityID.Lime);
		Item.autoReuse = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX), muzzle = position + aim * 44f;
		new RingParticle(muzzle, EmberPelletProj.Ember, 4f, 28f, 12).Emit();
		for (int i = 0; i < 3; i++)
			new SmokeParticle(muzzle, aim.RotatedByRandom(0.5f) * Main.rand.NextFloat(1f, 3f), new Color(80, 45, 40), 0.4f, 1.1f, 28)
				.Emit();
		for (int i = 0; i < Pellets; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.28f) * Main.rand.NextFloat(1.4f, 1.8f),
				ModContent.ProjectileType<EmberPelletProj>(), damage, knockback, player.whoAmI);
		return false;
	}
}
