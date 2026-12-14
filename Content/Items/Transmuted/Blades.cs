using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

public class TideTrident : TransmutedItem
{
	public override void SetDefaults() {
		Reshape(ItemID.Trident, 48);
		Item.shoot = ModContent.ProjectileType<TideSpearProj>();
		Item.autoReuse = true;
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
		Projectile.NewProjectile(source, position, aim, type, damage, knockback, player.whoAmI);
		Projectile.NewProjectile(source, position + aim * 50f, aim * 13f, ModContent.ProjectileType<TideTridentShot>(),
			damage * 7 / 10, knockback, player.whoAmI);
		return false;
	}
}

public class NovaFury : TransmutedItem
{
	protected override int Origin => ItemID.Starfury;
	protected override Color Tint => new(255, 225, 140);

	public override void SetDefaults() {
		Reshape(Origin, 70);
		Item.shoot = ModContent.ProjectileType<NovaStarProj>();
		Item.shootSpeed = 16f;
		Item.autoReuse = true;
	}

	// Three stars leave the blade in a fan.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(source, player.MountedCenter + aim * 40f, velocity.RotatedBy(i * 0.22f), type, damage * 7 / 10,
				knockback, player.whoAmI);
		new TwinkleParticle(player.MountedCenter + aim * 44f, NovaStarProj.Cream, 20f, 14).Emit();
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(3))
			new TwinkleParticle(Main.rand.NextVector2FromRectangle(hitbox), Main.rand.NextBool() ? NovaStarProj.Gold : NovaStarProj.Cream,
				7f, 18).Emit();
	}

	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
		new TwinkleParticle(target.Center, NovaStarProj.Gold, 24f, 16).Emit();
}

public class TideMuramasa : TransmutedItem
{
	protected override int Origin => ItemID.Muramasa;
	protected override Color Tint => new(130, 225, 255);

	public override void SetDefaults() {
		Reshape(Origin, 95, ItemRarityID.Yellow);
		Item.shoot = ModContent.ProjectileType<WaterCutProj>();
		Item.shootSpeed = 1f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
		Projectile.NewProjectile(source, player.MountedCenter + aim * 90f, Vector2.Zero, type, damage * 7 / 10, knockback,
			player.whoAmI, aim.ToRotation());
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (Main.rand.NextBool(2))
			FlakeParticle.Spawn(Flake.Grain, Main.rand.NextVector2FromRectangle(hitbox), new Vector2(player.direction * 1.5f, -1f),
				Main.rand.NextBool(3) ? WaterCutProj.Foam : WaterCutProj.Water, 22, 0.2f);
	}
}
