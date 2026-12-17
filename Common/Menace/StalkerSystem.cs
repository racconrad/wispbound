using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Menace;

namespace Wispbound.Common.Menace;

/// <summary>Now and then, in the dark, one stalker picks up somebody's trail.</summary>
public class StalkerSystem : ModSystem
{
	// Seconds on average between visits, and the quiet after one.
	private const int ExpertEvery = 420, MasterEvery = 270, Rest = 600;
	private int rest = Rest;

	public override void ClearWorld() => rest = Rest;

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 60 != 0 || !Menace.On) return;
		int type = ModContent.NPCType<Stalker>();
		if (NPC.AnyNPCs(type)) {
			rest = Rest;
			return;
		}
		if (rest > 0) {
			rest--;
			return;
		}
		foreach (Player player in Main.ActivePlayers) {
			bool dark = !Main.dayTime || player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;
			if (!dark || !Menace.At(player) || !Main.rand.NextBool(Main.masterMode ? MasterEvery : ExpertEvery)) continue;
			int side = Main.rand.NextBool() ? 1 : -1;
			NPC.NewNPC(NPC.GetSource_NaturalSpawn(), (int)player.Center.X + side * 640, (int)player.Center.Y, type, Target: player.whoAmI);
			return;
		}
	}
}
