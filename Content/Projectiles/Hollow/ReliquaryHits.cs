using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Hollow;

/// <summary>Feeds every hit the owner lands on the cursed enemy into the Reliquary curse.</summary>
public class ReliquaryHits : GlobalNPC
{
	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer == player.whoAmI)
			ReliquaryCurse.Store(npc, player.whoAmI, damageDone);
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
		// The bolt feeds the curse itself and the burst must not refill the curse it came from.
		if (Main.myPlayer == projectile.owner && projectile.ModProjectile is not (ReliquaryBolt or ReliquaryBurst))
			ReliquaryCurse.Store(npc, projectile.owner, damageDone);
	}
}
