using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Wispbound.Common.Systems.Events;

/// <summary>Server-side world queries and spawning shared by the events.</summary>
internal static class EventWorld
{
	private const float StrayRange = 2600f;

	public static bool AnyBoss() {
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.type == NPCID.EaterofWorldsHead)
				return true;
		}
		return false;
	}

	public static void Announce(string key) {
		string full = "Mods.Wispbound.Events." + key;
		var color = new Color(150, 220, 190);
		if (Main.netMode == NetmodeID.Server)
			ChatHelper.BroadcastChatMessage(NetworkText.FromKey(full), color);
		else
			Main.NewText(Language.GetTextValue(full), color);
	}

	public static IEnumerable<Player> Players(Vector2 center, float range = float.MaxValue) {
		// ActivePlayers is a ref struct and cannot be used inside an iterator.
		for (int i = 0; i < Main.maxPlayers; i++) {
			Player player = Main.player[i];
			if (player.active && !player.dead && !player.ghost && Vector2.Distance(player.Center, center) <= range)
				yield return player;
		}
	}

	public static Vector2 Ground(float worldX, float nearWorldY) {
		int x = Utils.Clamp((int)(worldX / 16f), 10, Main.maxTilesX - 10);
		int y = Utils.Clamp((int)(nearWorldY / 16f), 20, Main.maxTilesY - 20);
		while (y > 20 && WorldGen.SolidTile(x, y))
			y--;
		while (y < Main.maxTilesY - 20 && !WorldGen.SolidTile(x, y))
			y++;
		return new Vector2(x * 16 + 8, y * 16);
	}

	/// <summary>Spawns an event-owned NPC with its bottom center at the position; null when the NPC list is full.</summary>
	public static NPC Spawn(int type, Vector2 bottom) {
		int index = NPC.NewNPC(new EntitySource_WorldEvent(), (int)bottom.X, (int)bottom.Y, type);
		if (index >= Main.maxNPCs)
			return null;

		NPC npc = Main.npc[index];
		npc.GetGlobalNPC<EventNPC>().InEvent = true;
		npc.netUpdate = true;
		if (Main.netMode == NetmodeID.Server)
			NetMessage.SendData(MessageID.SyncNPC, number: index);
		return npc;
	}

	/// <summary>Counts living event enemies, dropping those left far from both the anchor and every player.</summary>
	public static int CountEnemies() {
		int count = 0;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.friendly || !npc.GetGlobalNPC<EventNPC>().InEvent)
				continue;
			bool near = Vector2.Distance(npc.Center, EventSystem.Anchor) <= StrayRange;
			foreach (Player _ in Players(npc.Center, StrayRange))
				near = true;
			if (near)
				count++;
			else
				Remove(npc);
		}
		return count;
	}

	public static void RemoveEnemies() {
		foreach (NPC npc in Main.ActiveNPCs) {
			// A dying NPC is still dropping its loot when its kill ends the event.
			if (npc.life > 0 && npc.GetGlobalNPC<EventNPC>().InEvent)
				Remove(npc);
		}
	}

	private static void Remove(NPC npc) {
		npc.active = false;
		if (Main.netMode == NetmodeID.Server)
			NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
	}

	public static void Give(Player player, int itemType, int stack = 1) =>
		Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), itemType, stack);
}
