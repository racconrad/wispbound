using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles
{
	public class CrescentWave : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 36;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			// two solid frames flicker while it flies, the last two are the crescent breaking apart
			Projectile.frame = Projectile.timeLeft > 14 ? Projectile.timeLeft / 5 % 2 : Projectile.timeLeft > 7 ? 2 : 3;
			if (Projectile.timeLeft < 12) {
				Projectile.alpha += 20;
			}
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);
			}
		}

		public override bool PreDraw(ref Color lightColor) => CenteredDraw.Sprite(Projectile);
	}
}
