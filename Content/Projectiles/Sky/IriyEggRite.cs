using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Sky;

// The summon: the crystal egg climbs the sky while the two sisters' lights circle it, ever tighter,
// until it breaks and they come down. ai[0] is the player who offered it.
public class IriyEggRite : ModProjectile
{
	public const int Ascent = 180;
	private const float Climb = 6.5f;

	private float Progress => 1f - Projectile.timeLeft / (float)Ascent;

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 600;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Ascent;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		float t = Progress;
		Projectile.velocity = new Vector2(0f, -MathHelper.Lerp(Climb, 0.2f, t));
		Projectile.rotation = MathF.Sin(Projectile.timeLeft * 0.8f) * 0.3f * t * t;
		if (Main.dedServ) return;
		Lighting.AddLight(Projectile.Center, 0.7f, 0.6f, 0.9f);
		if (Projectile.timeLeft % 30 == 0)
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = t - 0.4f, Volume = 0.6f }, Projectile.Center);
		new SparkParticle(Light(true), Main.rand.NextVector2Circular(0.5f, 0.5f), IriyVfxColors.Sun, 1.3f, 26, 0.95f).Emit();
		new SparkParticle(Light(false), Main.rand.NextVector2Circular(0.5f, 0.5f), IriyVfxColors.Moon, 1.3f, 26, 0.95f).Emit();
	}

	// Each sister's light on its orbit, opposite the other: faster and closer as the egg climbs.
	private Vector2 Light(bool solar) {
		float t = Progress;
		float angle = t * 8f + t * t * 24f + (solar ? 0f : MathHelper.Pi);
		float radius = MathHelper.Lerp(90f, 14f, t * t);
		return Projectile.Center + new Vector2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius * 0.45f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float t = Progress;
		VfxTextures.Bloom(Main.spriteBatch, Light(true) - Main.screenPosition, IriyVfxColors.Sun, 26f, 1f);
		VfxTextures.Bloom(Main.spriteBatch, Light(false) - Main.screenPosition, IriyVfxColors.Moon, 26f, 1f);
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Color.White, 30f + 70f * t, 0.3f + 0.7f * t);
		return true;
	}

	public override Color? GetAlpha(Color lightColor) => Color.White;

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) Shatter(Projectile.Center);
		if (Main.netMode != NetmodeID.MultiplayerClient) IriyAltar.Arrive(Main.player[(int)Projectile.ai[0]], Projectile.Center);
	}

	private static void Shatter(Vector2 at) {
		SoundEngine.PlaySound(SoundID.Shatter, at);
		SoundEngine.PlaySound(SoundID.Item122, at);
		VfxShake.BossIntro(at);
		ImpactVfx.Drama(at, IriyVfxColors.Sun, 1.3f);
		ImpactVfx.Drama(at, IriyVfxColors.Moon, 0.9f);
		for (int i = 0; i < 70; i++) {
			Dust shard = Dust.NewDustPerfect(at, i % 2 == 0 ? DustID.BlueCrystalShard : DustID.PinkCrystalShard,
				Main.rand.NextVector2Circular(12f, 12f), 0, default, 1.5f);
			shard.noGravity = i % 3 != 0;
			Vector2 dir = (i * MathHelper.TwoPi / 70f).ToRotationVector2();
			new SparkParticle(at, dir * Main.rand.NextFloat(5f, 15f), i % 2 == 0 ? IriyVfxColors.Sun : IriyVfxColors.Moon, 1.5f, 36, 0.93f).Emit();
		}
	}
}
