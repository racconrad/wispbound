using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using S = Wispbound.Common.Vfx.Bosses.IntroScenes;

namespace Wispbound.Common.Vfx.Bosses;

// How the screen frames the entrance.
internal enum IntroFrame { Cinema, Eyelid, Curtains, Slant, Flash, Dusk }

// How the name arrives.
internal enum IntroTitle { Rise, Typed, Slam, Tremble, Clash, Breathe }

// Scene is what this boss alone does on arrival; at tick Hit it lands, with its sound, a shake and a burst of its matter.
internal readonly record struct IntroProfile(IntroFrame Frame, IntroTitle Title, Color Color, int Dust, SoundStyle Sound, Action<IntroStage> Scene, int Hit = 74);

// One entrance per boss. The epithet under the name is Mods.Wispbound.Intro.<key>.
internal static class BossIntroTable
{
	private static readonly Dictionary<string, IntroProfile> Profiles = new() {
		[nameof(NPCID.KingSlime)] = new(IntroFrame.Cinema, IntroTitle.Slam, new(80, 150, 255), DustID.t_Slime, SoundID.Item167, S.KingSlime, 55),
		[nameof(NPCID.EyeofCthulhu)] = new(IntroFrame.Eyelid, IntroTitle.Tremble, new(235, 60, 70), DustID.Blood, SoundID.ForceRoar, S.EyeOfCthulhu, 85),
		[nameof(NPCID.EaterofWorldsHead)] = new(IntroFrame.Slant, IntroTitle.Tremble, new(170, 105, 220), DustID.CorruptGibs, SoundID.NPCDeath10, S.EaterOfWorlds, 58),
		[nameof(NPCID.BrainofCthulhu)] = new(IntroFrame.Eyelid, IntroTitle.Breathe, new(220, 60, 90), DustID.Blood, SoundID.Item103, S.Brain),
		[nameof(NPCID.QueenBee)] = new(IntroFrame.Cinema, IntroTitle.Clash, new(255, 195, 50), DustID.Honey2, SoundID.Item97, S.QueenBee, 76),
		[nameof(NPCID.SkeletronHead)] = new(IntroFrame.Dusk, IntroTitle.Slam, new(225, 215, 175), DustID.Bone, SoundID.ScaryScream, S.Skeletron, 72),
		[nameof(NPCID.Deerclops)] = new(IntroFrame.Flash, IntroTitle.Tremble, new(170, 225, 255), DustID.Snow, SoundID.DeerclopsScream, S.Deerclops, 64),
		[nameof(NPCID.WallofFlesh)] = new(IntroFrame.Cinema, IntroTitle.Slam, new(230, 80, 90), DustID.Blood, SoundID.NPCDeath10, S.WallOfFlesh),
		[nameof(NPCID.QueenSlimeBoss)] = new(IntroFrame.Flash, IntroTitle.Breathe, new(255, 130, 230), DustID.PinkTorch, SoundID.Item28, S.QueenSlime),
		[nameof(NPCID.TheDestroyer)] = new(IntroFrame.Slant, IntroTitle.Typed, new(255, 70, 60), DustID.RedTorch, SoundID.Item15, S.Destroyer, 80),
		[nameof(NPCID.Retinazer)] = new(IntroFrame.Eyelid, IntroTitle.Clash, new(255, 60, 60), DustID.RedTorch, SoundID.Item33, S.Retinazer),
		[nameof(NPCID.Spazmatism)] = new(IntroFrame.Eyelid, IntroTitle.Clash, new(130, 230, 70), DustID.CursedTorch, SoundID.Item34, S.Spazmatism, 72),
		[nameof(NPCID.SkeletronPrime)] = new(IntroFrame.Slant, IntroTitle.Slam, new(190, 205, 220), DustID.Electric, SoundID.Item22, S.SkeletronPrime, 76),
		[nameof(NPCID.Plantera)] = new(IntroFrame.Curtains, IntroTitle.Breathe, new(235, 110, 170), DustID.JungleGrass, SoundID.Roar, S.Plantera),
		[nameof(NPCID.Golem)] = new(IntroFrame.Cinema, IntroTitle.Slam, new(255, 165, 50), DustID.Stone, SoundID.Item14, S.Golem),
		[nameof(NPCID.DukeFishron)] = new(IntroFrame.Curtains, IntroTitle.Clash, new(70, 200, 220), DustID.Water, SoundID.Zombie20, S.DukeFishron),
		[nameof(NPCID.HallowBoss)] = new(IntroFrame.Flash, IntroTitle.Typed, new(255, 190, 240), DustID.RainbowMk2, SoundID.Item161, S.Empress),
		[nameof(NPCID.CultistBoss)] = new(IntroFrame.Dusk, IntroTitle.Typed, new(130, 140, 255), DustID.PurpleTorch, SoundID.Item117, S.Cultist, 76),
		[nameof(NPCID.MoonLordCore)] = new(IntroFrame.Dusk, IntroTitle.Slam, new(90, 240, 210), DustID.Vortex, SoundID.Zombie92, S.MoonLord, 80),

		["UnfinishedTale"] = new(IntroFrame.Cinema, IntroTitle.Typed, new(235, 205, 140), DustID.RainbowMk2, SoundID.Item8, S.UnfinishedTale, 72),
		["ElderWisp"] = new(IntroFrame.Dusk, IntroTitle.Rise, new(255, 214, 118), DustID.RainbowMk2, SoundID.Item29, S.ElderWisp),
		["ThresholdGuardian"] = new(IntroFrame.Cinema, IntroTitle.Rise, new(255, 130, 70), DustID.Torch, SoundID.Item74, S.ThresholdGuardian, 93),
		["SunkenForeman"] = new(IntroFrame.Cinema, IntroTitle.Tremble, new(255, 140, 50), DustID.Stone, SoundID.Item69, S.SunkenForeman),
		["Alkonost"] = new(IntroFrame.Flash, IntroTitle.Rise, new(255, 196, 80), DustID.GoldFlame, SoundID.Item29, S.Alkonost, 68),
		["Sirin"] = new(IntroFrame.Dusk, IntroTitle.Breathe, new(130, 160, 255), DustID.BlueTorch, SoundID.Item28, S.Sirin, 45),
		["HuntMaster"] = new(IntroFrame.Slant, IntroTitle.Slam, new(185, 235, 255), DustID.IceTorch, SoundID.Item119, S.HuntMaster, 62),
		["Poludnitsa"] = new(IntroFrame.Flash, IntroTitle.Tremble, new(255, 225, 140), DustID.GoldFlame, SoundID.Item163, S.Poludnitsa),
		["RaijuBeast"] = new(IntroFrame.Slant, IntroTitle.Tremble, new(150, 200, 255), DustID.Electric, SoundID.Item122, S.Raiju, 72),
		["ReedBailiff"] = new(IntroFrame.Cinema, IntroTitle.Typed, new(150, 200, 120), DustID.Water, SoundID.Zombie20, S.ReedBailiff),
		["LastInnocent"] = new(IntroFrame.Flash, IntroTitle.Breathe, new(255, 214, 110), DustID.GoldFlame, SoundID.Item29, S.LastInnocent, 74),
		["HollowSovereign"] = new(IntroFrame.Curtains, IntroTitle.Slam, new(110, 190, 255), DustID.BlueTorch, SoundID.Zombie92, S.HollowSovereign, 78),
		["OneEyedLikho"] = new(IntroFrame.Eyelid, IntroTitle.Breathe, new(190, 140, 255), DustID.PurpleTorch, SoundID.Item103, S.Likho, 78),
		["KoscheiDeathless"] = new(IntroFrame.Dusk, IntroTitle.Tremble, new(110, 255, 180), DustID.CursedTorch, SoundID.NPCDeath6, S.Koschei, 76),
		["BabaYaga"] = new(IntroFrame.Slant, IntroTitle.Clash, new(160, 230, 90), DustID.JungleGrass, SoundID.Zombie105, S.BabaYaga),
		["ZmeyGorynych"] = new(IntroFrame.Flash, IntroTitle.Slam, new(255, 110, 40), DustID.Torch, SoundID.DD2_BetsyScream, S.Zmey),
		["Vodyanoy"] = new(IntroFrame.Cinema, IntroTitle.Breathe, new(70, 210, 210), DustID.Water, SoundID.Item85, S.Vodyanoy, 70),
	};

	public static string Key(NPC npc) => npc.ModNPC?.Name ?? NPCID.Search.GetName(npc.type);

	public static bool Has(NPC npc) => Profiles.ContainsKey(Key(npc));

	public static IntroProfile For(NPC npc, Color fallback) => Profiles.TryGetValue(Key(npc), out IntroProfile profile)
		? profile : new(IntroFrame.Cinema, IntroTitle.Rise, fallback, DustID.RainbowMk2, SoundID.Roar, null);
}
