using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx.Weapons;

namespace Wispbound.Common.Vfx;

// Projectiles from the mod's weapons use that weapon's look instead of the generic per-mark overlay.
public sealed partial class ProjectileVfx
{
	private WeaponLook look;
	private bool lookResolved;

	private WeaponLook Look(Projectile p) {
		if (!lookResolved) {
			lookResolved = true;
			look = WeaponLooks.For(p);
		}
		return look;
	}

	private void TickWeapon(Projectile p) {
		// Whips keep their own tip particles; their centre is not where they strike.
		if (ProjectileID.Sets.IsAWhip[p.type] || p.Opacity < 0.1f || !VfxArt.Visible(p.Center, 180f)) {
			trail.Reset();
			return;
		}
		trail.Record(p.Center);
		ulong interval = p.minion || p.sentry ? 14u : 5u;
		if (p.velocity.LengthSquared() > 4f && (Main.GameUpdateCount + (ulong)p.whoAmI) % interval == 0)
			WeaponVfx.Shed(look, p.Center, -p.velocity * 0.1f);
	}

	private void DrawWeapon(Projectile p) {
		if (look.Width <= 0f || p.velocity.LengthSquared() < 6f || ProjectileID.Sets.IsAWhip[p.type]
			|| !VfxArt.Visible(p.Center, 180f)) return;
        bool electric = look.Trail == VfxTrails.TrailShape.Bolt;
        VfxTrails.QueueProjectile(p.Center, trail, electric ? look.Primary : Color.Lerp(Color.White, look.Primary, 0.55f), look.Secondary,
            electric ? System.MathF.Min(look.Width, 2.5f) : look.Width, p.Opacity * (electric ? 0.4f : 0.75f), look.Trail);
	}
}
