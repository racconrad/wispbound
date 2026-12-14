using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Moon;

// The starry night: stars pour down, the surface calms and critters come out. Rolled at dusk by BlueMoon.
public class StarNight : ModSystem
{
	private const float Starfall = 6f;
	private static readonly Color Gold = new(255, 232, 150);

	public static bool Active;

	public override void ClearWorld() => Active = false;

	public static void Set(bool active) {
		if (Main.netMode == NetmodeID.MultiplayerClient || Active == active) return;
		Active = active;
		if (!active) Star.starfallBoost = 1f;
		BlueMoon.Announce(active ? "Mods.Wispbound.Night.StarRises" : "Mods.Wispbound.Night.StarFades", Gold);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	public override void PostUpdateWorld() {
		if (!Active) return;
		if (Main.dayTime || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon || BlueMoon.Active) Set(false);
		else Star.starfallBoost = Starfall;
	}

	public override void SaveWorldData(TagCompound tag) {
		if (Active) tag["starNight"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => Active = tag.GetBool("starNight");

	public override void NetSend(BinaryWriter writer) => writer.Write(Active);

	public override void NetReceive(BinaryReader reader) => Active = reader.ReadBoolean();
}

public class StarNightSpawns : GlobalNPC
{
	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (!StarNight.Active || !spawnInfo.Player.ZoneOverworldHeight || spawnInfo.Invasion) return;
		// Key 0 is the vanilla spawn table: most of its share goes to harmless creatures.
		if (pool.ContainsKey(0)) pool[0] *= 0.3f;
		pool[NPCID.Firefly] = 0.35f;
		pool[NPCID.EnchantedNightcrawler] = 0.15f;
		pool[NPCID.Bunny] = 0.15f;
		pool[NPCID.Owl] = 0.1f;
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!StarNight.Active || !player.ZoneOverworldHeight) return;
		spawnRate = (int)(spawnRate * 1.6f);
		maxSpawns = (int)(maxSpawns * 0.7f);
	}
}
