using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Spectral hound of the Wild Hunt: pauses briefly in a howling telegraph, then bounds across terrain in parabolic leaps.</summary>
public class HuntHound : ModProjectile
{
	private const int WarningTicks = 38;

	public override string Texture => "Wispbound/Content/Projectiles/CadejoSpirit";

	private float Dir => Projectile.ai[0] >= 0f ? 1f : -1f;
	private bool Running => Projectile.localAI[0] >= WarningTicks;

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 700;

	public override void SetDefaults() {
		Projectile.width = 34;
		Projectile.height = 24;
		Projectile.hostile = true;
		Projectile.tileCollide = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 210;
		Projectile.alpha = 80;
		Projectile.aiStyle = -1;
	}

	public override bool CanHitPlayer(Player target) => Running;

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (oldVelocity.Y > 0f)
			Projectile.velocity.Y = -7.6f;
		if (MathF.Abs(Projectile.velocity.X) < 1f)
			Projectile.velocity.X = Dir * (Projectile.ai[1] > 0f ? Projectile.ai[1] : 7.5f);
		return false;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		Projectile.spriteDirection = (int)Dir;
		Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.55f);

		if (!Running) {
			Projectile.velocity = Vector2.Zero;
			if (!Main.dedServ && (int)Projectile.localAI[0] % 4 == 0) {
				VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(18f, 12f), new Vector2(Dir * 2.5f, -1f), DustID.TintableDustLighted, VfxPalette.For(this), 1.1f);
			}
			return;
		}

		float speed = Projectile.ai[1] > 0f ? Projectile.ai[1] : 7.5f;
		Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, Dir * speed, 0.14f);
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.34f, 10f);
		Projectile.rotation = Projectile.velocity.Y * 0.04f * Dir;

		if (!Main.dedServ && Main.rand.NextBool(3)) {
			VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.15f, DustID.TintableDustLighted, VfxPalette.For(this), 0.95f);
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Running) {
			float p = Math.Clamp(Projectile.localAI[0] / WarningTicks, 0f, 1f);
			Telegraph.Line(Projectile.Center, Projectile.Center + new Vector2(Dir * 260f, 0f),
				new Color(150, 225, 255) * (0.25f + 0.45f * p), 3f);
		}
		return true;
	}
}
