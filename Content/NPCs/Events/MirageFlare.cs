using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Ground heat-mirage pool: shimmers on the desert floor for ai[0] ticks, then flares low across the sand.</summary>
public class MirageFlare : ModProjectile
{
	private const int Width = 148;
	private const int Height = 64;
	private const int ActiveTicks = 30;

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	private int Warning => Math.Max(36, (int)Projectile.ai[0]);
	private bool Active => Projectile.localAI[0] >= Warning;

	private Rectangle Area => new((int)Projectile.Center.X - Width / 2, (int)Projectile.Center.Y - Height, Width, Height);

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 600;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.aiStyle = -1;
	}

	public override bool CanHitPlayer(Player target) => Active;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Active && Area.Intersects(targetHitbox);

	public override void AI() {
		int t = (int)++Projectile.localAI[0];
		if (t == Warning)
			BossAudio.Play(BossAudio.PoludnitsaFlare, Projectile.Center);
		if (t >= Warning + ActiveTicks) {
			Projectile.Kill();
			return;
		}
		if (!Main.dedServ && (Active || t % 3 == 0)) {
			Rectangle a = Area;
			var strip = new Rectangle(a.X, a.Y + Height - 12, a.Width, 12);
			if (Active)
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(strip), new Vector2(0f, -4.2f) + Main.rand.NextVector2Circular(2f, 2f),
					DustID.TintableDustLighted, BossColors.Alkonost, 1f);
			else
				Dust.NewDustDirect(strip.TopLeft(), strip.Width, strip.Height, DustID.Sand, 0f, -1.2f).noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		Rectangle a = Area;
		if (!Active) {
			float p = Math.Clamp(Projectile.localAI[0] / Warning, 0f, 1f);
			Color shimmer = new Color(255, 210, 95) * (0.14f + 0.34f * p);
			Telegraph.Box(new Rectangle(a.X, a.Bottom - 10, a.Width, 10), shimmer);
			Telegraph.Box(new Rectangle(a.X, a.Bottom - 3, a.Width, 3), new Color(255, 235, 140) * (0.4f + 0.5f * p));
			return false;
		}
		float fade = 1f - (Projectile.localAI[0] - Warning) / ActiveTicks;
		Telegraph.Box(a, new Color(255, 145, 55) * (0.58f * fade));
		Telegraph.Box(new Rectangle(a.X + 12, a.Y + 14, a.Width - 24, a.Height - 14), new Color(255, 235, 150) * (0.5f * fade));
		return false;
	}
}
