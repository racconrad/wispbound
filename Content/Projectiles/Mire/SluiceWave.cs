using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public class SluiceWave : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = 26;
		Projectile.height = 14;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 48;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;
	public override bool? CanDamage() => Projectile.ai[1] == 1f ? null : false;

	public override void AI() {
		if (Projectile.localAI[0] == 0f) {
			Projectile.localAI[0] = 1f;
			Projectile.timeLeft = 14 + (int)(Projectile.ai[0] * 32f);
		}

		float speed = Projectile.velocity.X;
		Projectile.spriteDirection = speed < 0f ? -1 : 1;
		Vector2 next = Projectile.position + new Vector2(speed, 0f);
		if (TraceGround(ref next, Projectile.ai[1] == 0f ? 112 : 16)) {
			if (Projectile.ai[1] == 0f) {
				Projectile.ai[1] = 1f;
				if (Main.myPlayer == Projectile.owner)
					Projectile.netUpdate = true;
			}
			Projectile.position = next;
		}
		else if (Main.myPlayer == Projectile.owner) {
			Projectile.Kill();
		}
	}

	private bool TraceGround(ref Vector2 point, int maxDrop) {
		for (int i = 0; Solid(point) && i < 16; i++)
			point.Y--;
		if (Solid(point))
			return false;

		for (int i = 0; i <= maxDrop; i++, point.Y++) {
			if (Solid(point + Vector2.UnitY))
				return true;
		}
		return false;
	}

	private bool Solid(Vector2 point) => Collision.SolidCollision(point + new Vector2(8, 0), Projectile.width - 16, Projectile.height, true);
}
