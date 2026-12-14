using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Corruption;

public partial class EvilEyeOrb
{
	private static readonly Color Violet = new(122, 71, 174);
	private static readonly Color Iris = new(238, 203, 47);
	private bool bolted;

	private NPC Watched => Projectile.ai[0] > 0f && Projectile.ai[0] <= Main.maxNPCs ? Main.npc[(int)Projectile.ai[0] - 1] : null;

	private void Gaze() {
		if (Main.dedServ) return;
		// Two motes circle the eye.
		if (Main.GameUpdateCount % 3 == 0) {
			Vector2 arm = (Main.GameUpdateCount * 0.2f).ToRotationVector2() * 13f;
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + arm, Vector2.Zero, Violet, 14, 0f);
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center - arm, Vector2.Zero, Iris, 10, 0f);
		}
		if (Watched == null) return;
		// The charge starts over when a bolt leaves.
		if (Projectile.ai[1] < 2f && bolted) new RingParticle(Projectile.Center, Iris, 4f, 24f, 12).Emit();
		bolted = Projectile.ai[1] >= 2f;
	}

	// A ring under the watched enemy that closes in as the next bolt charges.
	public override bool PreDraw(ref Color lightColor) {
		if (Watched is not { active: true } target) return true;
		float charge = MathHelper.Clamp(Projectile.ai[1] / 32f, 0f, 1f);
		float radius = Math.Max(target.width, target.height) * 0.5f + 8f + 14f * (1f - charge);
		PixelShapes.Ring(Main.spriteBatch, target.Center, radius, Vector2.One, Violet * (0.35f + 0.55f * charge));
		for (int i = 0; i < 4; i++) {
			Vector2 ray = (Main.GameUpdateCount * 0.04f + i * MathHelper.PiOver2).ToRotationVector2();
			PixelShapes.Line(Main.spriteBatch, target.Center + ray * (radius - 4f), target.Center + ray * (radius + 5f), Iris * 0.8f);
		}
		return true;
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		new RingParticle(Projectile.Center, Violet, 26f, 4f, 14, darkCore: true).Emit();
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Violet, 12, 3f, 0f);
	}
}
