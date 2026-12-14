using S = Wispbound.Common.Vfx.Kit.VfxTrails.TrailShape;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponLooks
{
	private static void AddForestAndRoot() {
		Add("WispiteSword", 0x8ff4ff, 0x3aa8c8, Cast.Arc, Mote.Glow, Hit.Cross, S.Taper, 0f);
		Add("MoonhoundBlade", 0xd8f0ff, 0x6a8cff, Cast.Cleave, Mote.Ribbon, Hit.Rise, S.Blade, 14f, "CrescentWave");
		Add("VoidReaver", 0x18e0f8, 0x6a35b8, Cast.Cleave, Mote.Shard, Hit.Implode, S.Collapse, 16f, "VoidReaverProj");
		Add("HollowCrownBow", 0xb0fcff, 0x6a35b8, Cast.Stab, Mote.Shard, Hit.Implode, S.Taper, 6f, "CrownBolt");
		Add("GauntletScepter", 0x18e0f8, 0x3f4478, Cast.Orbit, Mote.Shard, Hit.Burst, S.Blade, 6f, "GauntletMinion");
		Add("Thunderfork", 0xfff6a0, 0xe8a020, Cast.Stab, Mote.Spark, Hit.Fork, S.Bolt, 8f, "ThunderforkProj");
		Add("LanternDisc", 0xb8fff4, 0x46c8d8, Cast.Fan, Mote.Ribbon, Hit.Ring, S.Blade, 12f, "LanternDiscProj");
		Add("WhisperBow", 0xb8fff4, 0x46c8d8, Cast.Stab, Mote.Ribbon, Hit.Rise, S.Taper, 6f, "SpiritArrow");
		Add("FaeMoteWand", 0xd8ffe8, 0xff9cf0, Cast.Gather, Mote.Glow, Hit.Bloom, S.Plume, 6f, "FaeMote");
		Add("SpiritRiftScepter", 0x7affff, 0x202c78, Cast.Sigil, Mote.Ribbon, Hit.Implode, S.Collapse, 12f, "SpiritRift");
		Add("ShardCaster", 0xffb0e8, 0x8a60ff, Cast.Flash, Mote.Shard, Hit.Burst, S.Blade, 9f, "ShardBurst");
		Add("SerpentCoilTome", 0x70ffc8, 0x107860, Cast.Halo, Mote.Ribbon, Hit.Bloom, S.Plume, 11f, "SerpentCoil");
		Add("DeepSong", 0xb0fcff, 0x6a35b8, Cast.Notes, Mote.Bubble, Hit.Ring, S.Collapse, 7f, "DeepNote");
		Add("FacetYoyo", 0xff80d8, 0xffffff, Cast.Fan, Mote.Shard, Hit.Cross, S.Blade, 5f, "FacetYoyoProj");
		Add("BloomcapLauncher", 0xa8ff70, 0xc050a0, Cast.Puff, Mote.Smoke, Hit.Cloud, S.Plume, 8f, "SporePod");
		Add("BogLash", 0x90c850, 0x405820, Cast.Drip, Mote.Smoke, Hit.Splash, S.Plume, 6f, "BogLashWhip");
		Add("CloudCaller", 0xe8f0ff, 0xffe860, Cast.Column, Mote.Smoke, Hit.Pillar, S.Bolt, 5f, "StormCloud");
		Add("CadejoSpiritStaff", 0xfff0c0, 0x50e8ff, Cast.Orbit, Mote.Glow, Hit.Burst, S.Taper, 8f, "CadejoSpirit");
		Add("WispLanternStaff", 0xffd880, 0x50ebff, Cast.Orbit, Mote.Glow, Hit.Rise, S.Taper, 6f, "WispMinion");
		Add("DecoyBow", 0xffb860, 0x50d0c8, Cast.Flash, Mote.Glow, Hit.Ring, S.Taper, 6f, "DecoyLantern");
		Add("GuideStaff", 0xffe090, 0x78b048, Cast.Column, Mote.Glow, Hit.Bloom, S.Taper, 5f, "LanternBearer");
		Add("StrayingSickle", 0xa0f8d0, 0x308868, Cast.Twin, Mote.Ribbon, Hit.Cross, S.Blade, 10f, "StrayingSwing");
		Add("WaywardLantern", 0xffc870, 0xe06828, Cast.Halo, Mote.Glow, Hit.Rise, S.Plume, 9f, "WaywardWisp");
		Add("PilgrimBlade", 0xd0f0ff, 0x46c8b8, Cast.Cleave, Mote.Ribbon, Hit.Rise, S.Taper, 4f);
		Add("VowBow", 0x8ff4e8, 0xa06830, Cast.Stab, Mote.Glow, Hit.Cross, S.Plume, 4f, "VowArrow");
		Add("BeadWhip", 0x8ff4e8, 0x8a5830, Cast.Twin, Mote.Glow, Hit.Ring, S.Plume, 4f, "BeadWhipLash");
	}
}
