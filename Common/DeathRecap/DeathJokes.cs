using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace Wispbound.Common.DeathRecap;

// Now and then the death card adds an "official cause" that is anything but. Rare enough to stay funny.
internal static class DeathJokes
{
	private const int Variants = 3;

	// Text key of the joke, or null for none this time.
	public static string Pick(Player player, PlayerDeathReason reason) {
		string cause = Cause(player, reason);
		bool show = cause == "Any" ? Main.rand.NextBool(6) : Main.rand.NextBool(2);
		return show ? DeathRecapPlayer.Text(cause + (Main.rand.Next(Variants) + 1)) : null;
	}

	// The game's own death reasons number falls 0, drowning 1 and lava 2.
	private static string Cause(Player player, PlayerDeathReason reason) {
		if (reason.SourceOtherIndex == 0) return "Fall";
		if (reason.SourceOtherIndex == 1) return "Drown";
		if (reason.SourceOtherIndex == 2) return "Lava";
		if (reason.SourceNPCIndex >= 0 && reason.SourceNPCIndex < Main.maxNPCs && Main.npc[reason.SourceNPCIndex].aiStyle == NPCAIStyleID.Slime) return "Slime";
		if (reason.SourcePlayerIndex == player.whoAmI && reason.SourceProjectileType > 0) return "Self";
		return "Any";
	}
}
