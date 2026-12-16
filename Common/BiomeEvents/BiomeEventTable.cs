using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Menace;

namespace Wispbound.Common.BiomeEvents;

internal enum BiomeEvent : byte { None, Gale, DustDevils, Whiteout, SporeBloom, VoidBreath, BloodPulse, PrismFall, GhostTide, Thunderheads, Tremor, EmberStorm }

// How an event looks, and what falls or erupts while it lasts (one chance in Every each second).
internal readonly record struct EventLook(Color Tint, Color Mote, int Dust, Vector2 Drift, Color Haze, Hazard? Hazard, int Every, int Damage);

internal static class BiomeEventTable
{
	// The event that belongs to wherever the player stands; some places keep their own peace.
	public static BiomeEvent For(Player p) {
		if (p.ZoneDungeon || p.ZoneLihzhardTemple || p.ZoneMeteor || p.ZoneGlowshroom || p.ZoneShimmer) return BiomeEvent.None;
		if (p.ZoneUnderworldHeight) return BiomeEvent.EmberStorm;
		if (p.ZoneSkyHeight) return BiomeEvent.Thunderheads;
		if (p.ZoneCorrupt) return BiomeEvent.VoidBreath;
		if (p.ZoneCrimson) return BiomeEvent.BloodPulse;
		if (p.ZoneHallow) return BiomeEvent.PrismFall;
		if (p.ZoneJungle) return BiomeEvent.SporeBloom;
		if (p.ZoneSnow) return BiomeEvent.Whiteout;
		if (p.ZoneDesert || p.ZoneUndergroundDesert) return BiomeEvent.DustDevils;
		if (p.ZoneBeach) return BiomeEvent.GhostTide;
		return p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight ? BiomeEvent.Tremor : BiomeEvent.Gale;
	}

	public static EventLook Look(BiomeEvent kind) => kind switch {
		BiomeEvent.Gale => new(new(215, 235, 200), new(170, 230, 140), DustID.GrassBlades, new(7f, 0.6f), new(190, 210, 180), null, 0, 0),
		BiomeEvent.DustDevils => new(new(240, 205, 150), new(255, 215, 140), DustID.Sand, new(9f, -0.4f), new(190, 150, 90), Hazard.SandSpout, 4, 10),
		BiomeEvent.Whiteout => new(new(195, 210, 235), Color.White, DustID.Snow, new(5f, 4f), new(215, 225, 240), Hazard.Icicle, 4, 9),
		BiomeEvent.SporeBloom => new(new(170, 220, 160), new(150, 255, 90), DustID.JungleSpore, new(0.4f, -1f), new(60, 110, 50), Hazard.Spore, 5, 10),
		BiomeEvent.VoidBreath => new(new(170, 135, 215), new(180, 100, 255), DustID.Shadowflame, new(-0.6f, -1.4f), new(55, 30, 85), Hazard.Void, 5, 11),
		BiomeEvent.BloodPulse => new(new(225, 130, 130), new(255, 70, 80), DustID.Blood, new(0f, 6f), new(100, 20, 30), Hazard.Blood, 4, 11),
		BiomeEvent.PrismFall => new(new(215, 200, 245), Color.White, DustID.PinkFairy, new(-1.5f, 3f), new(160, 140, 200), Hazard.Prism, 3, 14),
		BiomeEvent.GhostTide => new(new(140, 200, 215), new(90, 255, 230), DustID.DungeonSpirit, new(0.3f, -0.8f), new(40, 90, 110), null, 0, 0),
		BiomeEvent.Thunderheads => new(new(150, 160, 185), new(255, 240, 150), DustID.Water, new(3f, 10f), new(70, 75, 90), Hazard.Lightning, 3, 12),
		BiomeEvent.Tremor => new(new(200, 185, 170), new(200, 180, 150), DustID.Stone, new(0f, 3f), new(110, 95, 80), Hazard.Rock, 3, 9),
		_ => new(new(255, 175, 130), new(255, 140, 50), DustID.Torch, new(0.8f, -2.5f), new(90, 40, 25), Hazard.Geyser, 3, 11),
	};
}
