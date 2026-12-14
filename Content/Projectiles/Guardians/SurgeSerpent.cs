using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

public class SurgeSerpent : GuardianShot
{
	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 16;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Friendly(24, DamageClass.Melee, 80, 4);
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.velocity = Projectile.velocity.RotatedBy(MathF.Cos(Projectile.timeLeft * 0.22f) * 0.11f);
		Lighting.AddLight(Projectile.Center, GuardianElement.Ocean.Mid.ToVector3() * 0.6f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Wet, 180);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 half = Projectile.Size * 0.5f;
		float fade = Math.Min(1f, Projectile.timeLeft / 15f);
		for (int i = Projectile.oldPos.Length - 1; i >= 0; i -= 2) {
			if (Projectile.oldPos[i] == Vector2.Zero) continue;
			Vector2 at = Projectile.oldPos[i] + half - Main.screenPosition;
			float size = 17f - i * 0.8f;
			VfxTextures.Bloom(Main.spriteBatch, at, GuardianElement.Ocean.Mid, size, 0.9f * fade);
			VfxArt.Ring(Main.spriteBatch, at, GuardianElement.Ocean.Light, 0f, size * 0.5f, 0.7f * fade);
		}
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Color.White, 9f, fade);
		return false;
	}
}
