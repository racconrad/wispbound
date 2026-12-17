using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Ogre: a boulder that rolls along the ground and hops what it runs into. ai[0]: rolling speed.
public class RollingBoulder : BossTrick
{
	protected override int Warn => 40;
	protected override int Life => 280;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Boulder}";

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.width = Projectile.height = 30;
	}

	public override bool ShouldUpdatePosition() => Age >= Warn;

	protected override void Move() {
		if (Age < Warn) return;
		Projectile.tileCollide = true;
		Projectile.velocity.X = Projectile.ai[0];
		Projectile.velocity.Y += 0.4f;
		Projectile.rotation += Projectile.ai[0] / 15f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Projectile.velocity.X != oldVelocity.X) {
			// Bumps count per obstacle: a run of them with no gap means a wall, not a step.
			if (Age - Projectile.localAI[2] > 12f) Projectile.localAI[1] = 0f;
			Projectile.localAI[2] = Age;
			if (++Projectile.localAI[1] > 3f) return true;
			Projectile.velocity.Y = -7f;
		}
		else if (oldVelocity.Y > 4f) {
			Projectile.velocity.Y = -oldVelocity.Y * 0.4f;
			SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
		}
		Projectile.netUpdate = true;
		return false;
	}

	public override void OnKill(int timeLeft) {
		SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
		for (int i = 0; i < 18; i++) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
	}
}
