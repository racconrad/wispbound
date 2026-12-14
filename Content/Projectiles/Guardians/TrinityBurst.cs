using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Guardians;

// ai[0]: the target. The three elements close in on it and burst together.
public class TrinityBurst : GuardianShot
{
	private const int Lifetime = 30, BurstAt = 8, Radius = 130;

	public override void SetDefaults() {
		Friendly(16, DamageClass.Summon, Lifetime, -1);
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage() => Projectile.timeLeft <= BurstAt ? null : false;

	public override void AI() {
		NPC prey = Main.npc[(int)Projectile.ai[0]];
		if (prey.active && Projectile.timeLeft > BurstAt) Projectile.Center = prey.Center;
		if (Projectile.timeLeft != BurstAt) return;
		Vector2 center = Projectile.Center;
		Projectile.width = Projectile.height = Radius;
		Projectile.Center = center;
		SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f }, center);
		for (int i = 0; i < 3; i++) {
			new RingParticle(center, TrinityWisp.Elements[i].Mid, 8f + i * 6f, Radius * (0.45f + i * 0.12f), 18 + i * 4).Emit();
			for (int j = 0; j < 8; j++)
				new SparkParticle(center, Main.rand.NextVector2Circular(8f, 8f), TrinityWisp.Elements[i].Mid, 1.1f, 20).Emit();
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.timeLeft <= BurstAt) return false;
		Vector2 center = Projectile.Center - Main.screenPosition;
		float closing = (Projectile.timeLeft - BurstAt) / (float)(Lifetime - BurstAt);
		for (int i = 0; i < 3; i++) {
			float angle = i * MathHelper.TwoPi / 3f + closing * 3f;
			Vector2 at = center + angle.ToRotationVector2() * (110f * closing);
			VfxTextures.Bloom(Main.spriteBatch, at, TrinityWisp.Elements[i].Mid, 16f, 0.95f);
			VfxArt.Line(Main.spriteBatch, at, center, TrinityWisp.Elements[i].Light, 2f, 0.7f * (1f - closing));
		}
		return false;
	}
}
