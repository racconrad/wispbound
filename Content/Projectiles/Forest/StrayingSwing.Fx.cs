using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Forest;

public partial class StrayingSwing
{
	private static readonly Color Jade = new(31, 151, 89);
	private static readonly Color Lime = new(142, 192, 121);
	private static readonly Color Petal = new(177, 46, 77);
	private static readonly Color Spectre = new(130, 238, 215);

	private void Shed() {
		Vector2 tip = Projectile.Center + Projectile.rotation.ToRotationVector2() * Reach;
		if (IsEcho && Age <= 1) FlakeParticle.Spray(Flake.Leaf, tip, Petal, 10, 3f, 0.08f);
		if ((int)Age % 3 == 0)
			FlakeParticle.Spawn(Flake.Leaf, tip, Main.rand.NextVector2Circular(1f, 1f), IsEcho ? Spectre : Lime, 30, 0.07f);
	}

	// The path the tip has just covered, brightest at the blade.
	private void DrawSmear() {
		float start = Projectile.ai[0] - 1.25f * Facing;
		float swept = MathHelper.Clamp((Projectile.rotation - start) * Facing, 0f, 1.6f);
		SwingSmear.Draw(Projectile.Center, Projectile.rotation, Facing, swept, Reach, IsEcho ? Spectre : Lime,
			IsEcho ? Spectre : Jade, IsEcho ? 0.55f : 0.85f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ) return;
		FlakeParticle.Spray(Flake.Leaf, target.Center, IsEcho ? Spectre : Jade, 6, 3f, 0.1f);
		FlakeParticle.Spray(Flake.Leaf, target.Center, Petal, 4, 2.5f, 0.1f);
	}
}
