using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Expanding harmonic wave arc sung by SirinCantor with a gentle sinusoidal ripple.</summary>
public class SirenSongWave : ModProjectile
{
	private ref float Phase => ref Projectile.ai[0];
	private ref float Age => ref Projectile.localAI[0];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 140;
	}

	public override void AI() {
		Age++;
		Vector2 perp = new Vector2(-Projectile.velocity.Y, Projectile.velocity.X).SafeNormalize(Vector2.UnitY);
		Projectile.position += perp * (float)Math.Sin(Age * 0.2f + Phase) * 0.9f;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.45f, 0.55f, 0.7f);
		if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(2f, 2f) * 0.15f,
				DustID.TintableDustLighted, BossColors.Sirin, 1f);
		}
	}
}
