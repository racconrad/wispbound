using System;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx;

// Beams, rings and warning lines reach far past their hitbox; with the default 480px they vanish while still on screen.
public sealed class ProjectileReach : ModSystem
{
	private const int Reach = 2000;

	public override void PostSetupContent() {
		foreach (ModProjectile projectile in Mod.GetContent<ModProjectile>()) {
			ref int fluff = ref ProjectileID.Sets.DrawScreenCheckFluff[projectile.Type];
			fluff = Math.Max(fluff, Reach);
		}
	}
}
