using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Items.Moon;

// The four moon weapons after a lunar transmutation, each with an attack of its own.
public class EclipseScythe : MoonCrescentBlade
{
	private const float Reach = 560f;
	private int swings;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 90;
		Item.shoot = ModContent.ProjectileType<EclipseDiscProj>();
		Item.shootSpeed = 16f;
		Item.rare = ItemRarityID.Yellow;
	}

	// A returning disc on every swing; every third one opens an eclipse on the cursor instead.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		if (++swings % 3 != 0) {
			Projectile.NewProjectile(source, position, velocity, type, damage * 6 / 10, knockback, player.whoAmI);
			return false;
		}
		Vector2 to = Main.MouseWorld - player.Center;
		Vector2 spot = player.Center + to.SafeNormalize(Vector2.UnitX) * Math.Min(Reach, to.Length());
		Projectile.NewProjectile(source, spot, Vector2.Zero, ModContent.ProjectileType<EclipseRiftProj>(), damage * 2, knockback,
			player.whoAmI);
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(2))
			new SparkParticle(Main.rand.NextVector2FromRectangle(hitbox), player.velocity * 0.3f, new Color(190, 120, 255), 1f, 18, 0.9f).Emit();
	}
}

public class HighTideBow : MoonBow
{
	protected override int Every => 3;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 75;
		Item.rare = ItemRarityID.Yellow;
	}

	// A wave of tide in place of the rain.
	protected override void Special(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 velocity, int damage, float knockback) =>
		Projectile.NewProjectile(source, player.Center, velocity.SafeNormalize(Vector2.UnitX) * 11f,
			ModContent.ProjectileType<TideWaveProj>(), damage * 5 / 2, knockback * 2f, player.whoAmI);
}

public class BrokenMoonTome : MoonTome
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 110;
		Item.shoot = ModContent.ProjectileType<MoonFallProj>();
		Item.rare = ItemRarityID.Yellow;
	}

	// A piece of the moon drops out of the sky onto the cursor.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Vector2 mark = Main.MouseWorld, from = mark + new Vector2(Main.rand.NextFloat(-120f, 120f), -600f);
		Projectile.NewProjectile(source, from, (mark - from).SafeNormalize(Vector2.UnitY) * 18f, type, damage, knockback,
			player.whoAmI, mark.Y);
		return false;
	}
}

public class GreatOwlStaff : MoonOwlStaff
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 62;
		Item.shoot = ModContent.ProjectileType<GreatOwlMinion>();
		Item.rare = ItemRarityID.Yellow;
	}
}
