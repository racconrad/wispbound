using System;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Storm;

public partial class RaijuMinion
{
	// Levels past this one only add damage.
	private const int TopForm = 4;
	private const int DamagePerLevel = 20;

	private int level = 1;
	private int Form => Math.Min(level, TopForm);

	// False once every charge is gone.
	private bool ReadLevel() {
		int charges = 0, damage = 0;
		int type = ModContent.ProjectileType<RaijuCharge>();
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.owner != Projectile.owner || other.type != type)
				continue;
			charges++;
			damage = Math.Max(damage, other.originalDamage);
		}
		level = Math.Max(1, charges);
		if (Main.myPlayer != Projectile.owner)
			return true;
		if (charges > 0)
			Projectile.originalDamage = damage + DamagePerLevel * (charges - 1);
		return charges > 0;
	}
}
