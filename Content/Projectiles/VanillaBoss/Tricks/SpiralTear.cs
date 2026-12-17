using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Eye of Cthulhu: a ring of tears that winds in on a spot. velocity is that spot, ai[0] the starting angle.
public class SpiralTear : BossTrick
{
	protected override int Warn => 40;
	protected override int Life => 170;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.BloodShot}";

	public override bool ShouldUpdatePosition() => false;

	protected override void Move() {
		int run = System.Math.Max(0, Age - Warn);
		float angle = Projectile.ai[0] + run * 0.045f;
		float radius = TrickMath.Spiral(run, Life - Warn, 300f);
		if (radius < 24f) Projectile.Kill();
		Projectile.Center = Projectile.velocity + angle.ToRotationVector2() * radius;
		Projectile.rotation = angle + MathHelper.Pi;
		if (Main.rand.NextBool(4)) Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Vector2.Zero).noGravity = true;
	}
}
