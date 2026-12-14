using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// A leaf that flies like part of a flock, leaning towards prey.
public class LeafDart : GuardianShot
{
	public override void SetDefaults() => Friendly(14, DamageClass.Magic, 150);

	public override void AI() {
		float wave = MathF.Sin(Projectile.timeLeft * 0.16f + Projectile.identity);
		Projectile.velocity = Projectile.velocity.RotatedBy(wave * 0.05f);
		if (Projectile.timeLeft < 135 && Closest(420f) is { } prey)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(prey.Center) * 9f, 0.08f);
		Lighting.AddLight(Projectile.Center, GuardianElement.Forest.Mid.ToVector3() * 0.4f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxTextures.Bloom(Main.spriteBatch, at, GuardianElement.Forest.Mid, 12f, 0.5f);
		VfxArt.Flare(Main.spriteBatch, at, GuardianElement.Forest.Mid, Projectile.velocity.ToRotation(), new Vector2(30f, 12f), 1f);
		return false;
	}
}

// A drifting bubble that bursts into a wide splash.
public class TideBubble : GuardianShot
{
	private const int BurstTicks = 3;

	public override void SetDefaults() {
		Friendly(24, DamageClass.Magic, 110, -1);
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		if (Projectile.timeLeft == BurstTicks) {
			Vector2 center = Projectile.Center;
			Projectile.width = Projectile.height = 100;
			Projectile.Center = center;
			Projectile.velocity = Vector2.Zero;
			SoundEngine.PlaySound(SoundID.Item54, center);
			new RingParticle(center, GuardianElement.Ocean.Light, 8f, 58f, 18).Emit();
			for (int i = 0; i < 14; i++)
				new SparkParticle(center, Main.rand.NextVector2Circular(6f, 6f), GuardianElement.Ocean.Mid, 0.9f, 18, 0.9f, 0.2f).Emit();
		}
		Projectile.velocity = Projectile.velocity * 0.975f + new Vector2(0f, -0.04f);
	}

	// timeLeft drops once more before the next AI, so an early burst is requested one tick above.
	private void Burst() {
		if (Projectile.timeLeft > BurstTicks) Projectile.timeLeft = BurstTicks + 1;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Burst();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Burst();
		Projectile.velocity = Vector2.Zero;
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.timeLeft <= BurstTicks) return false;
		Vector2 at = Projectile.Center - Main.screenPosition;
		float wobble = 13f + MathF.Sin(Projectile.timeLeft * 0.2f) * 1.5f;
		VfxTextures.Bloom(Main.spriteBatch, at, GuardianElement.Ocean.Mid, 17f, 0.4f);
		VfxArt.Ring(Main.spriteBatch, at, GuardianElement.Ocean.Light, 0f, wobble, 0.9f);
		VfxArt.Flare(Main.spriteBatch, at + new Vector2(-5f, -5f), Color.White, -0.7f, new Vector2(9f, 5f), 0.9f);
		return false;
	}
}

// An ember that wanders like a firefly until it finds something to burn.
public class SeekingEmber : GuardianShot
{
	public override void SetDefaults() => Friendly(14, DamageClass.Magic, 180);

	public override void AI() {
		if (Closest(360f) is { } prey && Projectile.timeLeft < 165)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(prey.Center) * 10f, 0.07f);
		else
			Projectile.velocity = Projectile.velocity.RotatedBy(MathF.Sin(Projectile.timeLeft * 0.09f + Projectile.identity) * 0.12f) * 0.985f;
		Lighting.AddLight(Projectile.Center, GuardianElement.Desert.Mid.ToVector3() * 0.5f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxTextures.Bloom(Main.spriteBatch, at, GuardianElement.Desert.Mid, 12f, 0.9f);
		VfxArt.Flare(Main.spriteBatch, at, GuardianElement.Desert.Light, Projectile.timeLeft * 0.15f, new Vector2(22f, 6f), 0.85f);
		return false;
	}
}
