using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Rays;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// Marks projectiles that paint themselves, so the generic overlay stays off them.
public interface IPaintedShot { }

internal enum ShotElement { Forest, Ocean, Desert }

// What the elemental arrows and the blaster shots share: colour, beam style and effect on hit.
internal static class ElementShots
{
	public static GuardianElement Of(ShotElement shot) => shot switch {
		ShotElement.Forest => GuardianElement.Forest,
		ShotElement.Ocean => GuardianElement.Ocean,
		_ => GuardianElement.Desert
	};

	public static RayStyle Ray(ShotElement shot) => shot switch {
		ShotElement.Forest => RayStyle.Poison,
		ShotElement.Ocean => RayStyle.Frost,
		_ => RayStyle.Fire
	};

	// Forest poisons and desert burns; ocean shots pierce instead.
	public static void Afflict(ShotElement shot, NPC target) {
		if (shot == ShotElement.Forest) target.AddBuff(BuffID.Poisoned, 240);
		else if (shot == ShotElement.Desert) target.AddBuff(BuffID.OnFire, 240);
	}

	public static void Pierce(Projectile projectile) {
		projectile.penetrate = 3;
		projectile.usesLocalNPCImmunity = true;
		projectile.localNPCHitCooldown = -1;
	}
}
