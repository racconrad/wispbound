using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Abyss;

// The crown bow's sword, called by a gauntlet's grip.
public class SeizeSword : CrownSword
{
	public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Summon;
	}
}
