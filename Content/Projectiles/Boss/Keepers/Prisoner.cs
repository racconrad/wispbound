using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A prisoner rises from a mark on the floor, then drifts after the player for three seconds. Harmless while it rises.
public class Prisoner : BossTrick
{
	protected override int Warn => 45;
	protected override int Life => Warn + 180;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.projFrames[Type] = 4;
	}

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (40, 64);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		for (int i = 0; i < 8; i++) Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch).noGravity = true;
	}

	protected override void Move() {
		if (Age < Warn) {
			Projectile.velocity = Vector2.Zero;
			return;
		}
		Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
		Projectile.velocity = (Projectile.velocity * 30f + (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 2.2f) / 31f;
	}

	// Frames: 0 rising, 1 reaching, 2 floating, 3 arms up.
	public override void AI() {
		base.AI();
		Projectile.frame = Age < Warn ? 0 : Age < Warn + 12 ? 1 : 2 + Age / 14 % 2;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Warn)
			VfxArt.Ring(Main.spriteBatch, Projectile.Bottom - Main.screenPosition, new Color(150, 170, 220), 0f, 24f * Age / Warn, 0.6f);
		return base.PreDraw(ref lightColor);
	}
}
