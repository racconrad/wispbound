using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Betsy: fire that hunts for a while, then loses interest and flies straight.
public class ChasingFlame : BossTrick
{
	private const int Hunts = 150;

	protected override int Life => 220;
	protected override int FramesFrom => ProjectileID.DD2BetsyFireball;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.DD2BetsyFireball}";

	protected override void Move() {
		if (Age >= Warn && Age < Hunts) {
			Player prey = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
			Vector2 wanted = (prey.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 8f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, 0.035f);
		}
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 0, default, 1.6f).noGravity = true;
	}
}
