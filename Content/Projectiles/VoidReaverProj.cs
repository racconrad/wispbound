using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class VoidReaverProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Void;
		public override string Texture => "Wispbound/Content/Items/Weapons/VoidReaver";

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.EnchantedBoomerang);
			AIType = ProjectileID.EnchantedBoomerang;
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
			Projectile.light = 0.3f;
		}
	}
}
