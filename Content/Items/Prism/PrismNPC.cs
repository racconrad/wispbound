using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Prism;

// What the Prism weapons leave on an enemy: sap buds (blade) and vines that join it to others (bow).
public class PrismNPC : GlobalNPC
{
	public const int VineTicks = 300;
	public const float VineShare = 0.35f, VineReach = 600f;
	public override bool InstancePerEntity => true;
	public int Buds, Vined;

	public override void PostAI(NPC npc) {
		if (Vined > 0) Vined--;
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Share(npc, player, hit, damageDone);

	public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) =>
		Share(npc, Main.player[projectile.owner], hit, damageDone);

	// A vined enemy passes part of each hit on to the others it is joined to.
	private void Share(NPC npc, Player player, NPC.HitInfo hit, int damageDone) {
		if (Vined <= 0 || player.whoAmI != Main.myPlayer) return;
		foreach (NPC other in Main.ActiveNPCs)
			if (other.whoAmI != npc.whoAmI && other.CanBeChasedBy() && other.GetGlobalNPC<PrismNPC>().Vined > 0 && other.Distance(npc.Center) < VineReach)
				other.SimpleStrikeNPC((int)(damageDone * VineShare), hit.HitDirection);
	}
}
