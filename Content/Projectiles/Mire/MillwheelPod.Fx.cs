using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Mire;

public partial class MillwheelPod
{
	private static readonly Color Water = new(72, 176, 232);
	private static readonly Color Leaf = new(72, 168, 56);
	private bool born;

	private void Drip() {
		if (Main.dedServ) return;
		if (!born) {
			born = true;
			new RingParticle(Projectile.Center, Water, 3f, 18f, 12).Emit();
		}
		if (Main.rand.NextBool(3))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center, -Projectile.velocity * 0.1f, Water, 20, 0.15f);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Water, 7, 3f, 0.22f);
		FlakeParticle.Spray(Flake.Leaf, Projectile.Center, Leaf, 4, 2.5f, 0.1f);
	}
}
