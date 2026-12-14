using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// Only the sight of a released moon. ai[0]: the moon; ai[1], ai[2]: where an echo left from.
public partial class MoonAuraProj : ModProjectile
{
	private const int Short = 40;

	private Blessing Kind => (Blessing)(int)Projectile.ai[0];
	private int Life => Math.Max(Short, MoonPowers.Duration(Kind));
	private int Age => Life - Projectile.timeLeft;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 12;
		ProjectileID.Sets.TrailingMode[Type] = 2;
		ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1200;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 600;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Projectile.localAI[0] == 0f) {
			Projectile.localAI[0] = 1f;
			Projectile.timeLeft = Life;
		}
		Player owner = Main.player[Projectile.owner];
		if (owner.dead || !owner.active) {
			Projectile.Kill();
			return;
		}
		// The pillar stays where it fell; the rest go with the wielder.
		if (Kind != Blessing.Fullness) Projectile.Center = owner.Center;
		if (!Main.dedServ) Shed();
	}

	private void Shed() {
		Color tint = MoonTide.Tint(Kind);
		Vector2 center = Projectile.Center;
		switch (Kind) {
			case Blessing.Fullness when Age == 8:
				new RingParticle(center, tint, 12f, 180f, 26).Emit();
				for (int i = 0; i < 50; i++)
					Spark(center, Main.rand.NextVector2Circular(9f, 4f), tint);
				break;
			case Blessing.Fullness:
				Spark(center + new Vector2(Main.rand.NextFloat(-30f, 30f), -Main.rand.NextFloat(220f)), new Vector2(0f, 4f), tint);
				break;
			case Blessing.Harvest when Age % 3 == 0:
				Vector2 from = Main.rand.NextVector2CircularEdge(70f, 70f);
				Spark(center + from, -from / 14f, Color.Gold);
				break;
			case Blessing.Eclipse when Age % 4 == 0:
				Spark(center + Main.rand.NextVector2Circular(30f, 30f), Vector2.Zero, new Color(170, 140, 255));
				break;
			case Blessing.Impulse:
				Spark(center + Main.rand.NextVector2Circular(10f, 18f), Vector2.Zero, tint);
				break;
		}
	}

	private static void Spark(Vector2 at, Vector2 speed, Color color) => new SparkParticle(at, speed, color, 1.1f, 24, 0.94f).Emit();
}
