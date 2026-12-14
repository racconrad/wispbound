using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Dungeon;

public class AllyBoneShard : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 120;
	}

	public override void AI() {
		Projectile.rotation += 0.25f;
		Lighting.AddLight(Projectile.Center, 0.25f, 0.15f, 0.4f);
	}
}
