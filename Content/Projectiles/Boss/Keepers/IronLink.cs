using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// An iron link that falls, bounces twice and is gone. ai0: bounces so far.
public class IronLink : BossTrick
{
	protected override int Warn => 20;
	protected override int Life => 240;

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (20, 54);
		Projectile.tileCollide = true;
	}

	protected override void Move() => Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 16f);

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (++Projectile.ai[0] > 2f) return true;
		Projectile.velocity.Y = -9f;
		return false;
	}
}
