using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Dark Mage: a scythe that flies out, stops and comes back the same way. ai[0], ai[1]: launch velocity.
public class ReturningScythe : BossTrick
{
	protected override int Warn => 30;
	protected override int Life => 170;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.DemonSickle}";

	protected override void Move() {
		Projectile.velocity = Age < Warn ? Vector2.Zero : new Vector2(Projectile.ai[0], Projectile.ai[1]) * TrickMath.Return(Age - Warn, 45);
		Projectile.rotation += 0.4f;
		if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero).noGravity = true;
	}
}
