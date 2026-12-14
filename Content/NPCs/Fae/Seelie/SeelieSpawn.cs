using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;

namespace Wispbound.Content.NPCs.Fae.Seelie;

public static class SeelieSpawn
{
	public static bool HasActiveBoss() {
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.boss)
				return true;
		}
		return false;
	}

	public static float Chance(SeelieKind kind, NPCSpawnInfo info) {
		if (info.Water || info.Invasion || HasActiveBoss())
			return 0f;

		Player p = info.Player;
		bool night = !Main.dayTime;
		bool underground = p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight;
		bool nightOrUnder = night || underground;

		return kind switch {
			SeelieKind.Firefly => p.ZonePurity && (p.ZoneOverworldHeight && night || underground) ? 0.03f : 0f,
			SeelieKind.Frost => p.ZoneSnow && nightOrUnder ? 0.035f : 0f,
			SeelieKind.Mirage => (p.ZoneDesert || p.ZoneUndergroundDesert) && nightOrUnder ? 0.035f : 0f,
			SeelieKind.Kodama => p.ZoneJungle && nightOrUnder ? 0.035f : 0f,
			SeelieKind.Foam => p.ZoneBeach && nightOrUnder ? 0.045f : 0f,
			SeelieKind.Prism => p.ZoneHallow && nightOrUnder ? 0.035f : 0f,
			SeelieKind.Spore => p.ZoneGlowshroom && nightOrUnder ? 0.045f : 0f,
			SeelieKind.Cloud => p.ZoneSkyHeight ? (night ? 0.05f : 0.015f) : 0f,
			SeelieKind.Quartz => p.InModBiome<GeodeBiome>() ? 0.045f : 0f,
			_ => 0f,
		};
	}

	public static IBestiaryInfoElement BiomeTag(SeelieKind kind) => kind switch {
		SeelieKind.Firefly => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
		SeelieKind.Frost => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
		SeelieKind.Mirage => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert,
		SeelieKind.Kodama => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle,
		SeelieKind.Foam => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
		SeelieKind.Prism => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
		SeelieKind.Spore => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
		SeelieKind.Cloud => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
		SeelieKind.Quartz => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
		_ => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
	};
}
