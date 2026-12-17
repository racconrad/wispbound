using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Vodyanoy: a bubble that rises from below and throws whoever it catches into the air.
public class LiftingBubble : BossTrick
{
	protected override int Warn => 35;
	protected override int Life => 200;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Bubble}";

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.width = Projectile.height = 26;
	}

	public override bool ShouldUpdatePosition() => Age >= Warn;

	protected override void Move() => Projectile.velocity = new Vector2(MathF.Sin(Age * 0.1f) * 1.2f, -4.5f);

	public override void OnHitPlayer(Player target, Player.HurtInfo info) {
		target.velocity.Y = -12f;
		// Being thrown is the attack; the landing must not be a second one.
		target.fallStart = (int)(target.position.Y / 16f);
		Projectile.Kill();
	}
}
