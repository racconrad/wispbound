using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Common.Systems.Temple;

namespace Wispbound.Common.Vanilla.Temple;

/// <summary>A woken temple sends far more of its creatures; the Golem's fight is left alone.</summary>
public class TempleFrenzy : GlobalNPC
{
	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!TempleSeal.Open || !player.ZoneLihzhardTemple || NPC.AnyNPCs(NPCID.Golem)) return;
		RoomKind? room = StructureRooms.At(player.Center);
		if (room == RoomKind.Sanctum) return;
		// Its rooms are already crowded nests, so they gain less than the corridors.
		spawnRate = Math.Max(1, spawnRate / (room == null ? 3 : 2));
		maxSpawns += room == null ? 8 : 4;
	}
}
