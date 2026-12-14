using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hallow;

public class PlumeSpark : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;
	private ref float Phase => ref Projectile.ai[0];
	private ref float Age => ref Projectile.localAI[0];
	private bool dropped;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 75;
	}

	public override void AI() {
		Age++;
		Vector2 perp = new(-Projectile.velocity.Y, Projectile.velocity.X);
		perp = perp.SafeNormalize(Vector2.UnitY);
		float wave = (float)Math.Cos(Age * 0.28f + Phase) * 0.55f;
		Projectile.position += perp * wave * 2.5f;
		Projectile.rotation += 0.25f;
		Lighting.AddLight(Projectile.Center, 0.65f, 0.35f, 0.5f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => DropOnce(target.Center);
	public override void OnKill(int timeLeft) => DropOnce(Projectile.Center);

	private void DropOnce(Vector2 pos) {
		// Only the primary bolt (Phase == 0) leaves a feather so each cast drops one feather cleanly.
		if (!dropped && Phase == 0f) {
			dropped = true;
			FallenFeather.Drop(Projectile, pos, FallenFeather.StyleMagic, Projectile.damage, Projectile.knockBack);
		}
	}
}
