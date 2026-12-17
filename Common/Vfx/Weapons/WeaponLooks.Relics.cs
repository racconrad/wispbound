using S = Wispbound.Common.Vfx.Kit.VfxTrails.TrailShape;

namespace Wispbound.Common.Vfx.Weapons;

// Moon gear, transmutations, lost relics, keeper and prism drops, and the guardians' special weapons.
internal static partial class WeaponLooks
{
	private static void AddRelics() {
		Add("MoonCrescentBlade", 0xd8e4ff, 0x8090d0, Cast.Arc, Mote.Glow, Hit.Ring, S.Blade, 12f, "MoonSlashProj");
		Add("EclipseScythe", 0xbe78ff, 0x281838, Cast.Cleave, Mote.Smoke, Hit.Implode, S.Blade, 14f, "EclipseDiscProj", "EclipseRiftProj");
		Add("MoonBow", 0xf0f4ff, 0x90b0ff, Cast.Stab, Mote.Glow, Hit.Fall, S.Taper, 4f, "MoonRainProj");
		Add("HighTideBow", 0x90e8ff, 0x2a68b0, Cast.Fan, Mote.Bubble, Hit.Splash, S.Plume, 10f, "TideWaveProj");
		Add("MoonTome", 0xfff4d0, 0xa0a8e0, Cast.Halo, Mote.Glow, Hit.Bloom, S.Plume, 9f, "MoonOrbProj");
		Add("BrokenMoonTome", 0xe8e0d0, 0x605870, Cast.Column, Mote.Shard, Hit.Pillar, S.Collapse, 12f, "MoonFallProj");
		Add("MoonOwlStaff", 0xe0e8ff, 0x7080b0, Cast.Orbit, Mote.Ribbon, Hit.Cross, S.Taper, 4f, "MoonOwlMinion");
		Add("GreatOwlStaff", 0xfff0c0, 0x6878c0, Cast.Halo, Mote.Ribbon, Hit.Fall, S.Plume, 6f, "GreatOwlMinion");
		Add("MoonGauntletScepter", 0xffe090, 0x8060c0, Cast.Sigil, Mote.Spark, Hit.Pillar, S.Blade, 8f, "MoonGauntletMinion");
		Add("MoonSerpentTome", 0xc0d0ff, 0x40508a, Cast.Sigil, Mote.Ribbon, Hit.Implode, S.Taper, 8f, "MoonSerpentProj");
		Add("MoonTrinityStaff", 0xf8f0ff, 0x9a80e0, Cast.Orbit, Mote.Glow, Hit.Ring, S.Bolt, 5f, "MoonTrinityWisp");
		Add("LunarFinchStaff", 0xffe8a0, 0x7090e0, Cast.Notes, Mote.Spark, Hit.Rise, S.Taper, 3f, "LunarFinchMinion");

		Add("PrismCaster", 0xffffff, 0xff70d0, Cast.Fan, Mote.Shard, Hit.Cross, S.Bolt, 6f, "PrismBurst");
		Add("PrismYoyo", 0xf0d0ff, 0x60e0ff, Cast.Orbit, Mote.Shard, Hit.Burst, S.Taper, 5f, "PrismYoyoProj");
		Add("FloodHook", 0x70d0f0, 0x184870, Cast.Arc, Mote.Bubble, Hit.Pillar, S.Plume, 10f, "FloodHookHead");

		// The lost heroes' weapons, woken by the Shimmer; the True forms burn brighter than the Enchanted ones.
		Add("EnchantedBow", 0xa8f0ff, 0x5a70e0, Cast.Stab, Mote.Spark, Hit.Cross, S.Taper, 4f, "LightArrowProj");
		Add("EnchantedStaff", 0xb0f8ff, 0x4878d8, Cast.Flash, Mote.Glow, Hit.Burst, S.Bolt, 6f, "LightLanceProj");
		Add("EnchantedLash", 0x98e8ff, 0x6080e8, Cast.Arc, Mote.Ribbon, Hit.Cross, S.Taper, 0f, "EnchantedWhip");
		Add("TrueBlade", 0xfff8c0, 0x60d0ff, Cast.Twin, Mote.Glow, Hit.Ring, S.Blade, 14f, "LightCrescentProj");
		Add("TrueBow", 0xffffe0, 0x50c0ff, Cast.Gather, Mote.Spark, Hit.Fork, S.Bolt, 5f);
		Add("TrueStaff", 0xffffff, 0x70b0ff, Cast.Column, Mote.Shard, Hit.Pillar, S.Bolt, 7f, "GuardianCrystalProj");

		Add("ArchiveTome", 0xf0e0b0, 0x4a5aa0, Cast.Gather, Mote.Shard, Hit.Fall, S.Taper, 5f, "SeekerBolt");
		Add("ShackleBlade", 0xa8b4c8, 0xff9a50, Cast.Cleave, Mote.Spark, Hit.Implode, S.Blade, 0f);
		Add("TollTome", 0xffc070, 0x8090a8, Cast.Halo, Mote.Spark, Hit.Ring, S.Plume, 0f, "TollRing");
		Add("WardenStaff", 0x98a8c0, 0xffb060, Cast.Sigil, Mote.Smoke, Hit.Cross, S.Taper, 4f, "WardenMinion");

		Add("SapBlade", 0xd0ff80, 0x5a8a30, Cast.Arc, Mote.Bubble, Hit.Bloom, S.Blade, 0f, "AreaBlast");
		Add("SporeTome", 0xb8ff90, 0x6a9040, Cast.Gather, Mote.Smoke, Hit.Cloud, S.Plume, 0f, "SporeLantern");
		Add("SproutStaff", 0xa0f070, 0x4a7a30, Cast.Drip, Mote.Glow, Hit.Rise, S.Taper, 3f, "SproutMinion");

		Add("CrystalGrimoire", 0xe0d0ff, 0x8a60e0, Cast.Gather, Mote.Shard, Hit.Burst, S.Taper, 5f, "GrimoireFocus");
		Add("RiftKey", 0xc890ff, 0x301848, Cast.Cleave, Mote.Ribbon, Hit.Implode, S.Blade, 12f, "RiftSlash");
		Add("SentryLanternStaff", 0xffb060, 0x8a3018, Cast.Sigil, Mote.Spark, Hit.Burst, S.Taper, 4f, "LanternSentry");
		Add("StormJavelin", 0xfff880, 0x5080ff, Cast.Stab, Mote.Spark, Hit.Pillar, S.Bolt, 6f, "JavelinProj");
	}
}
