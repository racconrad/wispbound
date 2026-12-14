using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public partial class MillwheelPod : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;
	public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = true;
		Projectile.timeLeft = 100;
	}

	public override void AI() {
		Drip();
		Projectile.velocity.Y += 0.14f;
		Projectile.rotation = Projectile.velocity.ToRotation();
	}
}
