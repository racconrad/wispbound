using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Moon;

// Once the Wall of Flesh has fallen the priestess comes down at night. Once a night at most, so her death costs until the next.
public class MoonArrival : ModSystem
{
	private const int Delay = 600;

	private bool came;

	public override void OnWorldLoad() => came = false;

	public override void PostUpdateWorld() {
		if (Main.dayTime) came = false;
		if (Main.netMode == NetmodeID.MultiplayerClient || came || Main.dayTime || !Main.hardMode || Main.time < Delay) return;
		came = true;
		int type = ModContent.NPCType<MoonPriestess>();
		if (NPC.AnyNPCs(type)) return;
		int index = NPC.NewNPC(NPC.GetSource_NaturalSpawn(), Main.spawnTileX * 16, Main.spawnTileY * 16, type);
		if (index >= Main.maxNPCs) return;
		Main.npc[index].homeless = true;
		Main.npc[index].netUpdate = true;
		ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.Wispbound.Moon.Arrived", Main.npc[index].GivenName),
			new Microsoft.Xna.Framework.Color(190, 210, 255));
	}
}
