using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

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

	// Gold and white sparks drifting down over the surface.
	public override void PostUpdateEverything() {
		if (Main.dedServ || Main.gameMenu || !Active || !Effects.Ambient || !Main.LocalPlayer.ZoneOverworldHeight) return;
		for (int i = 0; i < 2; i++) {
			Vector2 at = Main.screenPosition + new Vector2(Main.rand.Next(Main.screenWidth), Main.rand.Next(Main.screenHeight));
			new SparkParticle(at, new Vector2(Main.windSpeedCurrent, Main.rand.NextFloat(0.2f, 0.8f)),
				Color.Lerp(Gold, Color.White, Main.rand.NextFloat(0.6f)), Main.rand.NextFloat(0.5f, 1.1f), 80, 0.99f).Emit();
		}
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
		if (pool.ContainsKey(0)) pool[0] *= 0.2f;
		pool[NPCID.Firefly] = 0.9f;
		pool[NPCID.EnchantedNightcrawler] = 0.4f;
		pool[NPCID.Bunny] = 0.3f;
		pool[NPCID.Owl] = 0.2f;
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!StarNight.Active || !player.ZoneOverworldHeight) return;
		spawnRate = (int)(spawnRate * 0.7f);
		maxSpawns = (int)(maxSpawns * 1.2f);
	}
}
