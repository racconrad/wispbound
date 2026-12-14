using S = Wispbound.Common.Vfx.Kit.VfxTrails.TrailShape;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponLooks
{
	private static void AddBiomes() {
		Add("EchoStaff", 0xffd0f0, 0x7890ff, Cast.Halo, Mote.Bubble, Hit.Ring, S.Taper, 4f, "EchoRing");
		Add("KnockerCrewWhistle", 0xffc850, 0x8a6040, Cast.Puff, Mote.Spark, Hit.Fall, S.Taper, 0f, "KnockerCrewMiner");
		Add("KnockerMaul", 0xe0a868, 0x705040, Cast.Cleave, Mote.Shard, Hit.Fall, S.Plume, 12f, "MaulRock");
		Add("MinersLampBlaster", 0xfff0a0, 0xff9830, Cast.Flash, Mote.Spark, Hit.Burst, S.Taper, 4f, "LampPellet");
		Add("EvilEyeTome", 0xe060ff, 0x50ff80, Cast.Gather, Mote.Bubble, Hit.Implode, S.Collapse, 10f, "EvilEyeOrb");
		Add("JinxMusket", 0x9048c8, 0x101018, Cast.Puff, Mote.Smoke, Hit.Implode, S.Collapse, 6f, "JinxSlug");
		Add("LikhoCleaver", 0xc070f0, 0x58106a, Cast.Cleave, Mote.Smoke, Hit.Cross, S.Collapse, 0f);
		Add("LikhoGazeStaff", 0xff70c0, 0x7020c0, Cast.Sigil, Mote.Bubble, Hit.Ring, S.Collapse, 6f, "LikhoFamiliar");
		Add("LeechRevolver", 0xff4858, 0x600818, Cast.Flash, Mote.Smoke, Hit.Splash, S.Taper, 3f, "VampiricRound");
		Add("SanguineChalice", 0xff3050, 0xff9090, Cast.Drip, Mote.Glow, Hit.Splash, S.Plume, 10f, "BloodTitheBolt");
		Add("UpirSaber", 0xff6070, 0x300008, Cast.Arc, Mote.Ribbon, Hit.Splash, S.Blade, 0f, "UpirSwing");
		Add("UpirSwarmStaff", 0xd03060, 0x200818, Cast.Orbit, Mote.Smoke, Hit.Cross, S.Taper, 5f, "UpirBatling");
		Add("Hourglass", 0xf8d890, 0xa87830, Cast.Halo, Mote.Spark, Hit.Implode, S.Collapse, 8f, "HourglassPulse");
		Add("MirageBow", 0xffe8b0, 0x70e0e8, Cast.Stab, Mote.Smoke, Hit.Rise, S.Plume, 0f);
		Add("NoonSickle", 0xffd040, 0xff7020, Cast.Twin, Mote.Spark, Hit.Ring, S.Blade, 13f, "HeatShimmerWave");
		Add("ScarabLantern", 0x60e0b0, 0xe8c040, Cast.Column, Mote.Shard, Hit.Burst, S.Taper, 4f, "ScarabMinion");
		Add("CharnelBellStaff", 0xe8e0c8, 0x8858c0, Cast.Halo, Mote.Smoke, Hit.Fall, S.Taper, 6f, "MarrowHound");
		Add("GashadokuroSutra", 0xf0ecd8, 0x6030a0, Cast.Gather, Mote.Shard, Hit.Fall, S.Collapse, 9f, "ChatteringSkull", "GashadokuroSkull");
		Add("OssuaryCleaver", 0xfff4d8, 0xa890c0, Cast.Arc, Mote.Shard, Hit.Fall, S.Blade, 11f, "MarrowSlash", "ReassembledBoneAlly");
		Add("RibcageRepeater", 0xd8d0b8, 0x9060d0, Cast.Fan, Mote.Shard, Hit.Fork, S.Blade, 4f, "MarrowBolt");
		Add("MasterChisel", 0xffc0f0, 0xc050a0, Cast.Stab, Mote.Shard, Hit.Fork, S.Blade, 0f, "ChiselFacets");
		Add("PolishingLens", 0xffffff, 0xff70d0, Cast.Gather, Mote.Spark, Hit.Cross, S.Taper, 5f, "LensBeam");
		Add("PrismRock", 0x80f0ff, 0xff80e0, Cast.Fan, Mote.Glow, Hit.Burst, S.Blade, 6f, "PrismPebble", "SlingPrism");
		Add("StoneflowerScepter", 0xffa0c8, 0x80c890, Cast.Sigil, Mote.Shard, Hit.Bloom, S.Plume, 5f, "StoneflowerPetal");
		Add("FirebirdCenser", 0xffd060, 0xff4820, Cast.Column, Mote.Ribbon, Hit.Pillar, S.Plume, 12f, "PlumeSpark");
		Add("PlumeSabre", 0xfff0b0, 0xff60b0, Cast.Twin, Mote.Ribbon, Hit.Bloom, S.Blade, 12f, "PlumeSlash");
		Add("QuillLongbow", 0xffffe0, 0xffb040, Cast.Stab, Mote.Glow, Hit.Pillar, S.Blade, 5f, "QuillArrow");
		Add("ZharPerchStaff", 0xffe880, 0xff7840, Cast.Orbit, Mote.Ribbon, Hit.Pillar, S.Plume, 7f, "ZharChick");
		Add("KoshcheiNeedle", 0xe0c0ff, 0x402060, Cast.Stab, Mote.Spark, Hit.Implode, S.Collapse, 5f, "NeedleStab");
		Add("NestedCasket", 0xb890f0, 0xc8a860, Cast.Sigil, Mote.Glow, Hit.Implode, S.Collapse, 4f, "CasketSentry");
		Add("NestedCrossbow", 0xc8a0ff, 0x584080, Cast.Flash, Mote.Shard, Hit.Ring, S.Collapse, 7f, "NestedBolt");
		Add("ReliquaryTome", 0xffe0a0, 0x8040d0, Cast.Halo, Mote.Shard, Hit.Rise, S.Collapse, 8f, "ReliquaryBolt");
		Add("KodamaColonyStaff", 0xe8fff0, 0x68c878, Cast.Column, Mote.Bubble, Hit.Rise, S.Taper, 0f, "KodamaSprite");
		Add("KodamaRattle", 0xd0ffd8, 0xa07848, Cast.Notes, Mote.Glow, Hit.Burst, S.Taper, 5f, "KodamaRattleHead");
		Add("RootBlade", 0xa8d868, 0x6a4828, Cast.Cleave, Mote.Ribbon, Hit.Bloom, S.Plume, 0f, "RootSnare");
		Add("SeedSpitter", 0xc8f060, 0x388028, Cast.Fan, Mote.Ribbon, Hit.Splash, S.Plume, 4f, "VineBridgeSeed");
	}
}
