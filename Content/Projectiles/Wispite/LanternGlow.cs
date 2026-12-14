using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Wispite
{
	public class LanternGlow : ModProjectile
	{
		private static readonly Color Teal = new(90, 235, 215);

		public override string Texture => "Terraria/Images/Projectile_0";

		public override bool PreDraw(ref Color lightColor) => false;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Lighting.AddLight(Projectile.Center, Teal.ToVector3() * 1.1f);
			if (Projectile.timeLeft % 8 == 0) WispFlame.Emit(Projectile.Center, Vector2.Zero, Teal, 0.9f, 1, 3f);
		}
	}
}
