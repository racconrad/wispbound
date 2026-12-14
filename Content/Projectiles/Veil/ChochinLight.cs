using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class ChochinLight : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 14;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 40;
		}

		public override bool? CanDamage() => false;
		public override bool? CanCutTiles() => false;

		public override void AI() {
			if (!Main.dedServ)
				Lighting.AddLight(Projectile.Center, 0.12f, 0.32f, 0.42f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * MathHelper.Clamp(Projectile.timeLeft / 10f, 0f, 1f);
	}
}
