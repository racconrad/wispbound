using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// The tome's moon: it swells for a second and bursts, at once if it meets an enemy or a wall. Full grown it hits harder.
public class MoonOrbProj : ModProjectile
{
	private const int Grow = 50, Life = 60, Burst = 4, Blast = 170;
	private static readonly Color Silver = new(190, 210, 255);

	private float Grown => Math.Min(1f, Projectile.ai[0] / Grow);
	private bool Bursting => Projectile.timeLeft <= Burst;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.ai[0]++;
		Projectile.velocity *= 0.97f;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.6f, 1f);
		if (Projectile.timeLeft == Burst) Explode();
		if (!Bursting && Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center + Main.rand.NextVector2Circular(20f, 20f), Projectile.velocity * 0.1f, Silver, 0.8f, 22, 0.92f).Emit();
	}

	protected virtual void Explode() {
		Projectile.velocity = Vector2.Zero;
		Projectile.tileCollide = false;
		Projectile.Resize(Blast, Blast);
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.4f }, Projectile.Center);
		new RingParticle(Projectile.Center, Silver, 10f, Blast / 2f, 20).Emit();
		for (int i = 0; i < 30; i++)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(8f, 8f), Silver, 1.1f, 26, 0.9f).Emit();
	}

	private void Hasten() {
		if (Projectile.timeLeft > Burst + 1) Projectile.timeLeft = Burst + 1;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.6f + 0.4f * Grown;

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Hasten();

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = Vector2.Zero;
		Hasten();
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		Vector2 at = Projectile.Center - Main.screenPosition;
		float radius = 10f + 26f * Grown;
		VfxArt.Flare(Main.spriteBatch, at, Silver, 0f, new Vector2(radius * 3.6f), 0.8f);
		VfxArt.Flare(Main.spriteBatch, at, Color.White, 0f, new Vector2(radius * 1.6f), 1f);
		VfxArt.SoftRing(Main.spriteBatch, at, Silver, radius, 5f, 1f, 0f, Vector2.One);
		return false;
	}
}
