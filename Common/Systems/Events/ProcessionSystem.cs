using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>While the Spirit Veil is up, tsukumogami file past someone on the surface.</summary>
public class ProcessionSystem : ModSystem
{
	private const int Interval = 60 * 25;
	private const int Length = 6;
	private int timer;

	public override void ClearWorld() => timer = 0;

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;
		if (!SpiritVeilSystem.VeilActive) {
			// The first procession follows soon after the Veil rises.
			timer = Interval - 300;
			return;
		}
		if (++timer < Interval)
			return;
		timer = 0;
		if (EventWorld.AnyBoss() || Marching())
			return;

		foreach (Player player in Main.ActivePlayers) {
			if (!player.dead && player.ZoneOverworldHeight && player.townNPCs < 3) {
				Spawn(player);
				return;
			}
		}
	}

	private static bool Marching() {
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.ModNPC is Tsukumogami)
				return true;
		}
		return false;
	}

	// Natural NPCs, not event ones: they despawn normally once they march off.
	private static void Spawn(Player player) {
		int direction = Main.rand.NextBool() ? 1 : -1;
		int[] kinds = [
			ModContent.NPCType<PossessedLantern>(),
			ModContent.NPCType<PossessedUmbrella>(),
			ModContent.NPCType<PossessedSandal>(),
		];
		int leader = -1;
		for (int i = 0; i < Length; i++) {
			// Just past the screen edge, the head nearest the player.
			float x = player.Center.X - direction * (62 + i * 3) * 16;
			Vector2 feet = EventWorld.Ground(x, player.Center.Y - 240f);
			int index = NPC.NewNPC(new EntitySource_WorldEvent(), (int)feet.X, (int)feet.Y, kinds[i % kinds.Length],
				0, leader + 1, direction);
			if (index >= Main.maxNPCs)
				return;
			leader = index;
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.SyncNPC, number: index);
		}
	}
}
