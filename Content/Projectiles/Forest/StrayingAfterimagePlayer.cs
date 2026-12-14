using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Forest;

public class StrayingAfterimagePlayer : ModPlayer
{
	public override void DrawPlayer(Camera camera) {
		if (Player.ownedProjectileCounts[ModContent.ProjectileType<StrayingSwing>()] == 0) return;
		int currentDirection = Player.direction;
		Player.CompositeArmData currentArm = Player.compositeFrontArm;
		try {
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.owner != Player.whoAmI || projectile.ModProjectile is not StrayingSwing { DrawAfterimage: true } echo)
					continue;
				Player.direction = echo.Facing;
				Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, projectile.rotation - MathHelper.PiOver2);
				Main.PlayerRenderer.DrawPlayer(camera, Player, projectile.Center - Player.Size * 0.5f,
					0f, Player.fullRotationOrigin, 0.65f);
			}
		}
		finally {
			Player.direction = currentDirection;
			Player.compositeFrontArm = currentArm;
		}
	}
}
