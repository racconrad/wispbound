using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Mire;

public class MireWeaponHits : GlobalNPC
{
	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer == player.whoAmI)
			PopBud(npc, player.whoAmI, null);
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ || Main.myPlayer != projectile.owner)
			return;

		bool whip = ProjectileID.Sets.IsAWhip[projectile.type];
		if (projectile.ModProjectile is not (ReedSporeBud or ReedDart))
			PopBud(npc, projectile.owner, projectile);
		if (!whip)
			return;

		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == projectile.owner && shot.ModProjectile is MillwheelSentry wheel)
				wheel.WindUp();
		}
	}

	private static void PopBud(NPC npc, int owner, Projectile striker) {
		if (!npc.active || npc.life <= 0 || Main.player[owner].ownedProjectileCounts[ModContent.ProjectileType<ReedSporeBud>()] == 0)
			return;

		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == owner && shot.ModProjectile is ReedSporeBud bud && bud.IsAttachedTo(npc)) {
				bud.TryPop(striker, npc);
				return;
			}
		}
	}
}
