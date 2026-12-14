using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// The trident itself, thrust from the hand.
public class TideSpearProj : ModProjectile
{
	public override string Texture => "Wispbound/Content/Items/Transmuted/TideTrident";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ownerHitCheck = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = 90;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool PreAI() {
		Player player = Main.player[Projectile.owner];
		int duration = player.itemAnimationMax;
		player.heldProj = Projectile.whoAmI;
		if (Projectile.timeLeft > duration) Projectile.timeLeft = duration;
		Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX);
		float half = duration * 0.5f;
		float out_ = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
		Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * 30f, Projectile.velocity * 105f, out_);
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
			Projectile.Center - Projectile.velocity * 60f, 16f, ref point);
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D art = TextureAssets.Projectile[Type].Value;
		// The sprite points up and to the right, with its tip in that corner.
		Main.EntitySpriteDraw(art, Projectile.Center - Main.screenPosition, null, lightColor,
			Projectile.velocity.ToRotation() + MathHelper.PiOver4, new Vector2(art.Width, 0f), 1f, SpriteEffects.None);
		return false;
	}
}

// The trident of water each thrust sends ahead.
public class TideTridentShot : MoonDrawn
{
	private static readonly Color Water = new(90, 215, 230);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 40;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.7f);
		if (Main.rand.NextBool(2)) new SparkParticle(Projectile.Center, -Projectile.velocity * 0.15f, Water, 0.9f, 18, 0.92f).Emit();
	}

	public override void OnKill(int timeLeft) => MoonPixels.Burst(Projectile.Center, Water, 36f);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 ahead = Projectile.rotation.ToRotationVector2(), side = ahead.RotatedBy(MathHelper.PiOver2);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center - ahead * 34f, Projectile.Center, Water);
		for (int i = -1; i <= 1; i++) {
			Vector2 root = Projectile.Center + side * i * 9f;
			MoonPixels.Line(Main.spriteBatch, Projectile.Center - ahead * 8f, root, Water);
			MoonPixels.Line(Main.spriteBatch, root, root + ahead * (i == 0 ? 18f : 12f), Color.White);
		}
		return false;
	}
}

// Three wave crests that break across the foe a moment after the swing. ai[0]: the swing's angle.
public class WaterCutProj : MoonDrawn
{
	private const int Cut = 14, Delay = 14, Stagger = 3;
	internal static readonly Color Water = new(45, 150, 225), Foam = new(215, 240, 255);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 100;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Delay + Cut;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? CanDamage() => Projectile.timeLeft <= Cut ? null : false;

	private Vector2 Along => (Projectile.ai[0] + MathHelper.PiOver2).ToRotationVector2();

	public override void AI() {
		int since = Cut - Projectile.timeLeft;
		if (since < 0 || since % Stagger != 0 || since / Stagger > 2) return;
		FlakeParticle.Spray(Flake.Grain, Projectile.Center + Along * (since / Stagger - 1) * 30f, Foam, 7, 5f, 0.25f);
	}

	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch batch = Main.spriteBatch;
		if (Projectile.timeLeft > Cut) {
			// Drops gathering where the water will break.
			float near = (Projectile.timeLeft - Cut) / (float)Delay;
			for (int i = -1; i <= 1; i++)
				MoonPixels.Disc(batch, Projectile.Center + Along * i * (30f + 40f * near), 2f + 4f * (1f - near), Water);
			return false;
		}
		Vector2 behind = Projectile.Center - Projectile.ai[0].ToRotationVector2() * 40f;
		for (int i = 0; i < 3; i++) {
			int since = Cut - Projectile.timeLeft - i * Stagger;
			if (since < 0) continue;
			float t = 1f - since / (float)Cut;
			Vector2 at = behind + Along * (i - 1) * 30f;
			MoonPixels.Crescent(batch, at, Projectile.ai[0], 46f, 13f * t, Water, 1.5f);
			MoonPixels.Crescent(batch, at, Projectile.ai[0], 49f, 4f * t, Foam, 1.3f);
		}
		return false;
	}
}
