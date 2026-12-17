using System;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Plantera: petals that hang where a flower opened and then sway down. ai[0]: where in the sway it starts.
public class FallingPetal : BossTrick
{
	protected override int Warn => 45;
	protected override int Life => 320;
	protected override int FramesFrom => ProjectileID.FlowerPetal;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.FlowerPetal}";

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.tileCollide = true;
	}

	public override bool ShouldUpdatePosition() => Age >= Warn;

	protected override void Move() {
		Projectile.velocity.X = MathF.Cos(Age * 0.07f + Projectile.ai[0]) * 3f;
		Projectile.velocity.Y = 1.7f;
		Projectile.rotation = Projectile.velocity.X * 0.25f;
		if (!Main.dedServ && Main.rand.NextBool(12)) Dust.NewDustPerfect(Projectile.Center, DustID.Grass).noGravity = true;
	}
}
