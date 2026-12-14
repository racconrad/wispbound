using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Veil
{
	public class KarakasaPlayer : ModPlayer
	{
		public override void PreUpdateMovement() {
			if (OpenGuard() != null && Player.velocity.Y * Player.gravDir > 1.6f)
				Player.velocity.Y = 1.6f * Player.gravDir;
		}

		public override bool CanBeHitByProjectile(Projectile proj) => OpenGuard()?.Blocks(Player, proj) != true;

		private KarakasaGuard OpenGuard() {
			int type = ModContent.ProjectileType<KarakasaGuard>();
			if (Player.dead || Player.ownedProjectileCounts[type] == 0)
				return null;

			foreach (Projectile guard in Main.ActiveProjectiles) {
				if (guard.owner == Player.whoAmI && guard.type == type
					&& guard.ModProjectile is KarakasaGuard { IsOpen: true } open)
					return open;
			}
			return null;
		}
	}
}
