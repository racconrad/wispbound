using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx;

// Generic per-mark trail for the projectiles that no weapon look covers.
public sealed partial class ProjectileVfx
{
	private void QueuePixelTrail(Projectile p, VfxStyle profile, Color color, float radius, float opacity) {
		var (primary, secondary, shape) = profile switch {
			VfxStyle.Haunt => (Color.Lerp(Color.White, color, 0.35f), color, VfxTrails.TrailShape.Taper),
			VfxStyle.Spore => (new Color(220, 255, 175), color, VfxTrails.TrailShape.Plume),
			VfxStyle.Shard => (Color.White, color, VfxTrails.TrailShape.Blade),
			VfxStyle.Static => (Color.White, color, VfxTrails.TrailShape.Bolt),
			VfxStyle.Void => (color, new Color(24, 6, 46), VfxTrails.TrailShape.Collapse),
			_ => (Color.White, color, VfxTrails.TrailShape.Taper),
		};
		float width = p.hostile ? radius * 1.05f : radius * 0.92f;
		VfxTrails.QueueProjectile(p.Center, trail, primary, secondary, width, opacity * 0.8f, shape);
	}

	private static bool ShouldRenderPixelTrail(Projectile p, VfxStyle style, float radius) {
		if (style is VfxStyle.Default or VfxStyle.Neutral or VfxStyle.Static) return false;
		if (p.velocity.LengthSquared() < 6f) return false;
		if (p.hostile || p.CountsAsClass(DamageClass.Magic) || p.CountsAsClass(DamageClass.Melee))
			return radius >= 12f;
		return radius >= 16f;
	}
}
