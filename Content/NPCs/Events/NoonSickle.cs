using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Poludnitsa's golden noon sickle: sweeps outward along one curve and reaps back on an inverted return arc.</summary>
public class NoonSickle : ModProjectile
{
	private const int OutTicks = 56;
	private const int TotalTicks = 112;

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathSickle;

	private float Dir => Projectile.ai[0] >= 0f ? 1f : -1f;
	private float ArcSign => Projectile.ai[1] >= 0f ? 1f : -1f;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 42;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = TotalTicks;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		int age = TotalTicks - Projectile.timeLeft;
		float phase = age / (float)OutTicks;
		float vx = Dir * MathF.Cos(phase * MathHelper.PiOver2) * 11.5f;
		float vy = ArcSign * MathF.Sin(phase * MathHelper.Pi) * 3.8f;
		Projectile.velocity = new Vector2(vx, vy);
		Projectile.rotation += Dir * 0.38f;
		Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.18f);

		if (!Main.dedServ && Main.rand.NextBool(2)) {
			VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.12f, DustID.TintableDustLighted, BossColors.Alkonost, 1.15f);
		}
	}

	public override Color? GetAlpha(Color lightColor) => BossColors.Alkonost with { A = 220 };
}
