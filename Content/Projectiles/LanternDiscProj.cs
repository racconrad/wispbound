using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles
{
	public class LanternDiscProj : ModProjectile
	{
		public override string Texture => "Wispbound/Content/Items/Weapons/LanternDisc";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 38;
			Projectile.aiStyle = ProjAIStyleID.Boomerang;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void PostAI() {
			if (Main.dedServ) return;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);
			if (Main.rand.NextBool(2))
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(18f, 18f), DustID.BlueTorch, Vector2.Zero).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) => CenteredDraw.Sprite(Projectile);
	}
}
