using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons.Guardians;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// The blaster in the player's hand. Held, it charges; released early it spits three orbs, released full it fires
// the beam. ai[0] element, ai[1] charge; velocity is the aim.
public class BlasterHoldout : ModProjectile, IPaintedShot
{
	private const int FullCharge = 55, Cooldown = 18;

	private ShotElement Shot => (ShotElement)(int)Projectile.ai[0];
	private Vector2 Muzzle => Projectile.Center + Projectile.velocity * 20f;

	public override string Texture => "Wispbound/Content/Items/Weapons/Guardians/ElementalBlaster";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
	}

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead || owner.CCed || owner.HeldItem.ModItem is not ElementalBlaster blaster) {
			Projectile.Kill();
			return;
		}
		bool mine = Projectile.owner == Main.myPlayer;
		if (mine) {
			Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
			if (Vector2.DistanceSquared(aim, Projectile.velocity) > 0.001f) {
				Projectile.velocity = aim;
				Projectile.netUpdate = true;
			}
		}
		Projectile.Center = owner.MountedCenter + Projectile.velocity * 16f;
		Projectile.timeLeft = 2;
		owner.heldProj = Projectile.whoAmI;
		owner.ChangeDir(Projectile.velocity.X >= 0f ? 1 : -1);
		owner.itemTime = owner.itemAnimation = 2;
		owner.itemRotation = (Projectile.velocity * owner.direction).ToRotation();

		if (owner.channel) {
			if (Projectile.ai[1] < FullCharge && ++Projectile.ai[1] == FullCharge && mine)
				SoundEngine.PlaySound(SoundID.MaxMana, owner.Center);
			// Past a quick click pieces gather at the muzzle until the beam is ready.
			if (Projectile.ai[1] > 12f)
				GuardianFx.Gather(Muzzle, ElementShots.Of(Shot), Projectile.ai[1] / FullCharge, 36f);
			return;
		}
		if (!mine) return;
		Fire(owner);
		blaster.Advance();
		Projectile.Kill();
	}

	private void Fire(Player owner) {
		Vector2 aim = Projectile.velocity;
		if (Projectile.ai[1] >= FullCharge) {
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Muzzle, aim, ModContent.ProjectileType<BlasterBeam>(),
				Projectile.damage * 4, Projectile.knockBack * 2f, Projectile.owner, (float)Shot);
			GuardianFx.Release(Muzzle, aim.ToRotation(), ElementShots.Of(Shot), 0.9f);
			owner.velocity -= aim * 3f;
		}
		else {
			for (int i = -1; i <= 1; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Muzzle, aim.RotatedBy(i * 0.09f) * 11f,
					ModContent.ProjectileType<BlasterOrb>(), Math.Max(1, Projectile.damage * 2 / 5), Projectile.knockBack, Projectile.owner, (float)Shot);
			SoundEngine.PlaySound(SoundID.Item12 with { Pitch = 0.2f }, Muzzle);
		}
		owner.itemTime = owner.itemAnimation = Cooldown;
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D gun = ModContent.Request<Texture2D>(Texture, AssetRequestMode.ImmediateLoad).Value;
		bool left = Projectile.velocity.X < 0f;
		Main.EntitySpriteDraw(gun, Projectile.Center - Main.screenPosition, null, lightColor,
			Projectile.velocity.ToRotation() + (left ? MathHelper.Pi : 0f), gun.Size() * 0.5f, 1f,
			left ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
		return false;
	}
}
