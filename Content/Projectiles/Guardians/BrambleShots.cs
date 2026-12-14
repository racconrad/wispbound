using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

public class ThornSeed : GuardianShot
{
	public override void SetDefaults() {
		Friendly(10, DamageClass.Ranged, 240);
		Projectile.arrow = true;
	}

	public override void AI() => Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 16f);

	public override void OnKill(int timeLeft) {
		SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
		if (Projectile.owner != Main.myPlayer) return;
		// Three patches at most: the oldest withers when a new seed roots.
		int type = ModContent.ProjectileType<BramblePatch>();
		Projectile oldest = null;
		foreach (Projectile other in Main.ActiveProjectiles)
			if (other.owner == Projectile.owner && other.type == type && (oldest == null || other.timeLeft < oldest.timeLeft))
				oldest = other;
		if (oldest != null && Main.player[Projectile.owner].ownedProjectileCounts[type] >= 3) oldest.Kill();
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, type,
			Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxTextures.Bloom(Main.spriteBatch, at, GuardianElement.Forest.Mid, 10f, 0.8f);
		VfxArt.Flare(Main.spriteBatch, at, GuardianElement.Forest.Light, Projectile.velocity.ToRotation(), new Vector2(24f, 8f), 0.9f);
		return false;
	}
}

public class BramblePatch : GuardianShot
{
	private static readonly Color Stem = new(120, 90, 40);

	public override void SetDefaults() {
		Friendly(56, DamageClass.Ranged, 180, -1);
		Projectile.height = 26;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	// Falls until it finds ground to grip.
	public override void AI() => Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 8f);

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = Vector2.Zero;
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 foot = Projectile.Bottom - Main.screenPosition;
		float grow = Math.Min(1f, (180 - Projectile.timeLeft) / 12f) * Math.Min(1f, Projectile.timeLeft / 20f);
		for (int vine = -3; vine <= 3; vine++) {
			Vector2 from = foot + new Vector2(vine * 8f, 0f);
			for (int joint = 1; joint <= 3; joint++) {
				Vector2 to = from + new Vector2((vine + joint) % 2 == 0 ? 6f : -6f, (-9f + Math.Abs(vine)) * grow);
				VfxArt.Line(Main.spriteBatch, from, to, Stem, 4f, grow);
				VfxArt.Flare(Main.spriteBatch, to, GuardianElement.Forest.Mid, vine + joint, new Vector2(11f, 5f), 0.8f * grow);
				from = to;
			}
		}
		return false;
	}
}
