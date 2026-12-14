using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Guardians;

// Weapon projectiles with no sprite: everything seen is drawn by code.
public abstract class GuardianShot : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	protected NPC Closest(float range) {
		NPC best = null;
		float nearest = range * range;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Projectile.DistanceSQ(npc.Center);
			if (distance < nearest && npc.CanBeChasedBy(Projectile)) {
				nearest = distance;
				best = npc;
			}
		}
		return best;
	}

	protected void Friendly(int size, DamageClass damage, int lifetime, int pierce = 1) {
		Projectile.width = Projectile.height = size;
		Projectile.friendly = true;
		Projectile.DamageType = damage;
		Projectile.timeLeft = lifetime;
		Projectile.penetrate = pierce;
	}
}
