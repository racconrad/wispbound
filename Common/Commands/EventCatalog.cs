using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Events;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Systems.Underworld;

namespace Wispbound.Common.Commands;

// Every name /event accepts.
internal static class EventCatalog
{
	internal record Entry(Func<bool> Get, Action<bool> Set);

	private const double Noon = 27000;

	internal static readonly SortedDictionary<string, Entry> Entries = new() {
		["day"] = new(() => Main.dayTime, on => SetTime(on)),
		["night"] = new(() => !Main.dayTime, on => SetTime(!on)),
		["rain"] = new(() => Main.raining, on => { if (on) Main.StartRain(); else Main.StopRain(); }),
		["sandstorm"] = new(() => Sandstorm.Happening, on => { if (on) Sandstorm.StartSandstorm(); else Sandstorm.StopSandstorm(); }),
		["slimerain"] = new(() => Main.slimeRain, on => { if (on) Main.StartSlimeRain(); else Main.StopSlimeRain(); }),
		["bloodmoon"] = Night(() => Main.bloodMoon, on => Main.bloodMoon = on),
		["eclipse"] = new(() => Main.eclipse, on => { if (on) SetTime(true); Main.eclipse = on; }),
		["pumpkinmoon"] = Night(() => Main.pumpkinMoon, on => { if (on) Main.startPumpkinMoon(); else Main.stopMoonEvent(); }),
		["frostmoon"] = Night(() => Main.snowMoon, on => { if (on) Main.startSnowMoon(); else Main.stopMoonEvent(); }),
		["goblins"] = Invasion(InvasionID.GoblinArmy),
		["frostlegion"] = Invasion(InvasionID.SnowLegion),
		["pirates"] = Invasion(InvasionID.PirateInvasion),
		["martians"] = Invasion(InvasionID.MartianMadness),

		["bluemoon"] = Night(() => BlueMoon.Active, BlueMoon.Set),
		["starnight"] = Night(() => StarNight.Active, StarNight.Set),
		["veil"] = Night(() => SpiritVeilSystem.VeilActive, SpiritVeilSystem.SetActive),
		["kupala"] = World(EventId.KupalaNight, false),
		["millflood"] = World(EventId.MillFlood, null),
		["skystorm"] = World(EventId.SkyStorm, null),
		["wildhunt"] = World(EventId.WildHunt, false),
		["poludnitsa"] = World(EventId.PoludnitsaHour, true),
		["barrier"] = new(() => InfernalSeal.Holds, on => InfernalSealOverride.Forced = on),

		["lagmeter"] = new(() => LagMeter.Enabled, on => LagMeter.Enabled = on),
		["hardmode"] = new(() => Main.hardMode, on => Main.hardMode = on),
		["kingslime"] = new(() => NPC.downedSlimeKing, on => NPC.downedSlimeKing = on),
		["eye"] = new(() => NPC.downedBoss1, on => NPC.downedBoss1 = on),
		["evilboss"] = new(() => NPC.downedBoss2, on => NPC.downedBoss2 = on),
		["queenbee"] = new(() => NPC.downedQueenBee, on => NPC.downedQueenBee = on),
		["skeletron"] = new(() => NPC.downedBoss3, on => NPC.downedBoss3 = on),
		["deerclops"] = new(() => NPC.downedDeerclops, on => NPC.downedDeerclops = on),
		["queenslime"] = new(() => NPC.downedQueenSlime, on => NPC.downedQueenSlime = on),
		["mechs"] = new(() => NPC.downedMechBossAny,
			on => NPC.downedMechBoss1 = NPC.downedMechBoss2 = NPC.downedMechBoss3 = NPC.downedMechBossAny = on),
		["plantera"] = new(() => NPC.downedPlantBoss, on => NPC.downedPlantBoss = on),
		["golem"] = new(() => NPC.downedGolemBoss, on => NPC.downedGolemBoss = on),
		["fishron"] = new(() => NPC.downedFishron, on => NPC.downedFishron = on),
		["empress"] = new(() => NPC.downedEmpressOfLight, on => NPC.downedEmpressOfLight = on),
		["cultist"] = new(() => NPC.downedAncientCultist, on => NPC.downedAncientCultist = on),
		["moonlord"] = new(() => NPC.downedMoonlord, on => NPC.downedMoonlord = on),
		["elderwisp"] = new(() => DownedBossSystem.downedElderWisp, on => DownedBossSystem.downedElderWisp = on),
		["sovereign"] = new(() => DownedBossSystem.downedHollowSovereign, on => DownedBossSystem.downedHollowSovereign = on),
		["threshold"] = new(() => DownedBossSystem.downedThreshold, on => DownedBossSystem.downedThreshold = on),
		["alkonost"] = new(() => IriySystem.downedAlkonostSirin, on => IriySystem.downedAlkonostSirin = on),
		["babayaga"] = Boss("BabaYaga"),
		["likho"] = Boss("OneEyedLikho"),
		["vodyanoy"] = Boss("Vodyanoy"),
		["koschei"] = Boss("KoscheiDeathless"),
		["zmey"] = Boss("ZmeyGorynych"),
		["foreman"] = Boss("SunkenForeman"),
		["oracle"] = Boss("UnfinishedTale"),
		["innocent"] = Boss("LastInnocent"),
	};

	private static void SetTime(bool day) {
		if (Main.dayTime == day) return;
		Main.dayTime = day;
		Main.time = 0;
	}

	// Switching one of these on in daylight brings the night with it.
	private static Entry Night(Func<bool> get, Action<bool> set) => new(get, on => {
		if (on) SetTime(false);
		set(on);
	});

	private static Entry Invasion(int id) => new(() => Main.invasionType == id, on => {
		if (on) Main.StartInvasion(id);
		else Main.invasionType = InvasionID.None;
	});

	private static Entry World(EventId id, bool? day) => new(() => EventSystem.Current == id, on => {
		if (!on) {
			EventSystem.End(false);
			return;
		}
		if (day is bool wanted) SetTime(wanted);
		if (day == true) Main.time = Noon;
		EventSystem.Start(id, Main.LocalPlayer.Center);
	});

	private static Entry Boss(string name) => new(() => DownedBossSystem.Downed.Contains(name), on => {
		if (on) DownedBossSystem.Downed.Add(name);
		else DownedBossSystem.Downed.Remove(name);
	});
}
