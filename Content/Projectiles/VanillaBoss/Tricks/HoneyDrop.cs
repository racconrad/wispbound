using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Queen Bee: honey that falls and stays on the floor, slowing whoever wades in it. ai[0]: 1 once landed.
public class HoneyDrop : BossTrick
{
	private const int Stay = 300, Across = 96;

	protected override int Warn => 0;
	protected override int Life => 420;

	private bool Landed => Projectile.ai[0] == 1f;

	public override string Texture => $"Terraria/Images/Item_{ItemID.HoneyBlock}";

	public override bool? CanDamage() => Landed ? false : null;

	protected override void Move() {
		if (!Landed) {
			// Born inside a cave roof, it falls through it first.
			if (!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)) Projectile.tileCollide = true;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 9f);
			return;
		}
		// Stopped a tick after touching, so the last step still carries it down to the floor.
		Projectile.velocity = Vector2.Zero;
		Rectangle patch = new((int)Projectile.Center.X - Across / 2, (int)Projectile.Bottom.Y - 16, Across, 20);
		Player player = Main.LocalPlayer;
		if (!Main.dedServ && player.active && !player.dead && player.Hitbox.Intersects(patch)) player.AddBuff(BuffID.Slow, 60);
		if (!Main.dedServ && Main.rand.NextBool(6))
			Dust.NewDust(patch.TopLeft(), patch.Width, 8, DustID.Honey2, 0f, -0.5f);
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.ai[0] = 1f;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Stay;
		Projectile.netUpdate = true;
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Landed) Draw(Projectile.Center, 0f, 1f);
		else
			for (int x = -Across / 2 + 8; x < Across / 2; x += 16)
				Draw(new Vector2(Projectile.Center.X + x, Projectile.Bottom.Y - 8f), 0f, System.Math.Min(0.7f, Projectile.timeLeft / 40f));
		return false;
	}
}
