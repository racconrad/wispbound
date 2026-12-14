using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Crimson;

public class UpirBloodDrop : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.hostile = true;
		Projectile.timeLeft = 110;
	}

	public override void AI() {
		// Hangs briefly in air (0.5 s telegraph) before plummeting downward.
		if (++Projectile.ai[0] > 30f)
			Projectile.velocity.Y = Microsoft.Xna.Framework.MathHelper.Clamp(Projectile.velocity.Y + 0.35f, -2f, 9f);
		if (!Main.dedServ && Main.rand.NextBool(3))
			VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f, Vector2.Zero, DustID.TintableDustLighted, new Color(255, 72, 88), 1f);
	}
}
