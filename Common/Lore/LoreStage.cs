namespace Wispbound.Common.Lore;

// How far the world has come, as the newest stage whose comments the townsfolk may make. Free of game types.
internal static class LoreStage
{
	public static int Of(bool boss, bool skeletron, bool wall, bool plantera, bool golem, bool cultist, bool moonLord) {
		bool[] done = { true, boss, skeletron, wall, plantera, golem, cultist, moonLord };
		for (int stage = done.Length - 1; stage > 0; stage--)
			if (done[stage]) return stage;
		return 0;
	}
}
