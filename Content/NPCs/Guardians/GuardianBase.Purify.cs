using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

// Serene guardians strike corrupt and infernal creatures, and reward a player who does the same beside them.
public abstract partial class GuardianBase
{
	private const int FavourNeeded = 3;

	private void Purify() {
		if (Main.netMode == NetmodeID.MultiplayerClient || (Main.GameUpdateCount + (ulong)NPC.whoAmI) % 60 != 0) return;
		NPC victim = null;
		float best = 600f * 600f;
		foreach (NPC other in Main.ActiveNPCs) {
			float distance = NPC.DistanceSQ(other.Center);
			if (distance < best && !other.boss && !other.dontTakeDamage && GuardianWatch.IsEvil(other)) {
				best = distance;
				victim = other;
			}
		}
		if (victim == null) return;
		victim.SimpleStrikeNPC(Main.hardMode ? 45 : 18, victim.Center.X > NPC.Center.X ? 1 : -1, noPlayerInteraction: true);
		NPC.ai[1] = victim.whoAmI;
		NPC.ai[3] = 18f;
		NPC.netUpdate = true;
	}

	protected virtual bool Gifts => true;

	public void Favour(Player player) {
		if (!Gifts || State != Serene || harmed || gifted || ++favour < FavourNeeded) return;
		gifted = true;
		Item.NewItem(NPC.GetSource_Loot(), player.getRect(), EssenceType);
		NPC.netUpdate = true;
	}
}
