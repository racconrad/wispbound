using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// The spot a leaping Custodian will land on: a ring that closes in as it nears. Harmless.
public class SlamMark : BossTrick
{
	// The whole leap, crouch included; the Custodian lands when it ends.
	public const int Ticks = 64;
	protected override int Warn => 9999;
	protected override int Life => Ticks;
	public override string Texture => "Terraria/Images/Projectile_0";

	protected override void Move() { }

	public override bool PreDraw(ref Color lightColor) {
		float left = Projectile.timeLeft / (float)Life;
		VfxArt.Ring(Main.spriteBatch, Projectile.Center - Main.screenPosition, new Color(150, 170, 220), 0f, 40f + 100f * left, 0.9f - 0.4f * left);
		return false;
	}
}
