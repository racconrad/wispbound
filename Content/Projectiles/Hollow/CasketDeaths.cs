using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Hollow;

/// <summary>Tells the local player's caskets that an enemy died nearby. HitEffect runs on every client; OnKill would be server-only.</summary>
public class CasketDeaths : GlobalNPC
{
	private bool counted;
	public override bool InstancePerEntity => true;

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (npc.life > 0 || counted || npc.friendly || npc.townNPC || npc.CountsAsACritter || (npc.realLife >= 0 && npc.realLife != npc.whoAmI))
			return;

		counted = true;
		if (Main.dedServ)
			return;

		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == Main.myPlayer && shot.ModProjectile is CasketSentry casket && shot.Distance(npc.Center) < CasketSentry.Range)
				casket.Open();
		}
	}
}
