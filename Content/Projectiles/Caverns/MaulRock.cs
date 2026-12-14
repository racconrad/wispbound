using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Caverns;

public class MaulRock : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.timeLeft = 120;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() => Fall(Projectile);

	internal static void Fall(Projectile rock) {
		rock.velocity.Y = MathHelper.Min(rock.velocity.Y + 0.36f, 10f);
		rock.rotation += 0.11f;
	}
}
