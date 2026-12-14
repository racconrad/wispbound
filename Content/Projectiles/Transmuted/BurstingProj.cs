using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// Flies until it meets an enemy, a wall or its end, then bursts over a wider area.
public abstract class BurstingProj : MoonDrawn
{
	private const int Burst = 4;

	protected abstract int Blast { get; }
	protected abstract Color Glow { get; }

	protected bool Bursting => Projectile.timeLeft <= Burst;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	protected virtual void Fly() { }

	protected virtual void Exploded() { }

	public override void AI() {
		if (Projectile.timeLeft == Burst) {
			Projectile.velocity = Vector2.Zero;
			Projectile.tileCollide = false;
			Projectile.Resize(Blast, Blast);
			MoonPixels.Burst(Projectile.Center, Glow, Blast / 2f);
			Exploded();
		}
		if (Bursting) return;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, Glow.ToVector3() * 0.6f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center, -Projectile.velocity * 0.1f, Glow, 0.8f, 18, 0.92f).Emit();
		Fly();
	}

	protected void Land() {
		if (Projectile.timeLeft > Burst + 1) Projectile.timeLeft = Burst + 1;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Land();

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = Vector2.Zero;
		Land();
		return false;
	}
}
