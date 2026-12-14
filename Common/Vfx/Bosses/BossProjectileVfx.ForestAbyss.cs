using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Abyss;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class BossProjectileVfx
{
	private static void ForestAbyss(Projectile p) {
		Color spirit = BossColors.ElderTeal;
		switch (p.ModProjectile) {
			case ElderRoot:
				int age = 66 - p.timeLeft;
				Vector2 root = p.Bottom - new Vector2(0f, age < 36 ? 3f : Math.Min(92f, (age - 36) * 18f));
				new RibbonParticle(root, -Vector2.UnitY * (age < 36 ? 0.5f : 2f), spirit * 0.65f, 2f, 10,
					curl: 0.1f).Emit();
				break;
			case WispPath:
				float pathAge = 138 - p.timeLeft;
				float along = pathAge < 90 ? Math.Min(1f, pathAge / 45f) : (pathAge - 90) / 30f;
				if (along > 1f) return;
				Vector2 end = new(p.ai[0], p.ai[1]);
				Vector2 side = (end - p.Center).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
				Vector2 tip = Vector2.Lerp(p.Center, end, along) + side * p.ai[2] * MathF.Sin(along * MathHelper.TwoPi);
				new GlowParticle(tip, -Vector2.UnitY * 0.5f, spirit, pathAge < 90 ? 0.6f : 1.2f, 8).Emit();
				break;
		}
	}
}
