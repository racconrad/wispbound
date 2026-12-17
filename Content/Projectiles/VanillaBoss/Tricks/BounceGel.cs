using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// King Slime: balls of gel that keep bouncing off the floor.
public class BounceGel : BossTrick
{
	protected override int Warn => 24;
	protected override int Life => 260;
	protected override Color Tint => new(70, 120, 255, 200);

	public override string Texture => $"Terraria/Images/Item_{ItemID.Gel}";

	public override bool ShouldUpdatePosition() => Age >= Warn;

	protected override void Move() {
		if (Age < Warn) return;
		Projectile.tileCollide = true;
		Projectile.velocity.Y += 0.3f;
		Projectile.rotation += Projectile.velocity.X * 0.06f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (++Projectile.localAI[1] > 4f) return true;
		if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
		if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -System.Math.Max(6f, oldVelocity.Y * 0.85f);
		Projectile.netUpdate = true;
		if (!Main.dedServ)
			for (int i = 0; i < 6; i++)
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, -1f, 120, new Color(60, 120, 255));
		return false;
	}
}
