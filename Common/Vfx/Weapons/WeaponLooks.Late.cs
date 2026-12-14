using S = Wispbound.Common.Vfx.Kit.VfxTrails.TrailShape;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponLooks
{
	private static void AddLate() {
		Add("FogPitcher", 0xc8e8c8, 0x607868, Cast.Drip, Mote.Smoke, Hit.Cloud, S.Plume, 14f, "FogBank");
		Add("MillwheelRod", 0xa0c880, 0x786040, Cast.Sigil, Mote.Smoke, Hit.Splash, S.Taper, 0f, "MillwheelSentry");
		Add("ReedBlowpipe", 0xd0e870, 0x508838, Cast.Puff, Mote.Spark, Hit.Fork, S.Taper, 3f, "ReedDart", "ReedSporeBud");
		Add("SluiceHook", 0x90e0c8, 0x286870, Cast.Arc, Mote.Bubble, Hit.Splash, S.Plume, 8f, "SluiceHookHead", "SluiceWave");
		Add("ChronoCleaver", 0xc0ff90, 0xf0d870, Cast.Cleave, Mote.Bubble, Hit.Ring, S.Blade, 0f);
		Add("HourcapTome", 0xe0ffb0, 0xb070c0, Cast.Gather, Mote.Smoke, Hit.Bloom, S.Plume, 9f, "ChronoSporeOrb");
		Add("SporeRingBow", 0xb0ff80, 0xe86878, Cast.Stab, Mote.Bubble, Hit.Cloud, S.Plume, 5f, "RingSporeArrow");
		Add("ToadstoolDialStaff", 0xf08080, 0xb8ff90, Cast.Orbit, Mote.Bubble, Hit.Bloom, S.Taper, 4f, "RingSprite");
		Add("AnchorFlail", 0xb0c8d8, 0x305068, Cast.Cleave, Mote.Bubble, Hit.Splash, S.Taper, 9f, "AnchorFlailProj");
		Add("DrownedSailorBell", 0xa0f0e0, 0x306078, Cast.Halo, Mote.Bubble, Hit.Rise, S.Taper, 5f, "DrownedSailor");
		Add("TetheredHarpoon", 0xd8f8ff, 0x4890b0, Cast.Flash, Mote.Bubble, Hit.Fork, S.Taper, 4f, "HarpoonHead");
		Add("TideLadle", 0x80d8ff, 0x2060a0, Cast.Drip, Mote.Bubble, Hit.Splash, S.Plume, 13f, "TideFlood");
		Add("AlkonostLuteBlade", 0xffd870, 0x6fa0ff, Cast.Arc, Mote.Ribbon, Hit.Ring, S.Blade, 12f, "LullWave");
		Add("AlkonostHarp", 0xffd870, 0x5a8cff, Cast.Halo, Mote.Spark, Hit.Fork, S.Bolt, 6f, "AlkonostNoteProj");
		Add("SirinDirgeBow", 0x7a63d8, 0x5fd6d0, Cast.Stab, Mote.Spark, Hit.Fall, S.Taper, 6f, "SirinArrowProj", "SirinWispProj");
		Add("ChoraleLyre", 0xf2c75a, 0x7fe3e0, Cast.Notes, Mote.Ribbon, Hit.Ring, S.Taper, 8f, "ChoraleWave");
		Add("SirinHarpBow", 0x8f7be8, 0x5fd6d0, Cast.Notes, Mote.Spark, Hit.Rise, S.Taper, 6f, "DirgeArrow");
		Add("TwinSongStaff", 0xffd870, 0x7a63d8, Cast.Orbit, Mote.Ribbon, Hit.Bloom, S.Plume, 7f, "SongbirdDuo", "DuetNote");
		Add("IcicleSling", 0xd0f8ff, 0x60a0e0, Cast.Fan, Mote.Shard, Hit.Splash, S.Blade, 5f, "IcicleDrop");
		Add("MorozkoStaff", 0xf0ffff, 0x80c8f0, Cast.Arc, Mote.Smoke, Hit.Burst, S.Plume, 0f);
		Add("SnowMaidenStaff", 0xe8f4ff, 0xa0d8ff, Cast.Column, Mote.Shard, Hit.Cloud, S.Taper, 0f, "SpectralFae");
		Add("YukiBreath", 0xffffff, 0x90e0f0, Cast.Puff, Mote.Smoke, Hit.Rise, S.Plume, 11f, "YukiPuff");
		Add("GroundCoil", 0xfff880, 0x60d8ff, Cast.Sigil, Mote.Spark, Hit.Fork, S.Bolt, 7f, "GroundArc");
		Add("KamaitachiSickle", 0xe8ffe0, 0x80d8c0, Cast.Twin, Mote.Spark, Hit.Cross, S.Blade, 0f);
		Add("LightningRod", 0xffffc0, 0xffd020, Cast.Flash, Mote.Spark, Hit.Pillar, S.Bolt, 6f, "LightningRodShot");
		Add("RaijuStaff", 0xffee70, 0x5090ff, Cast.Orbit, Mote.Spark, Hit.Fork, S.Bolt, 5f, "RaijuMinion");
		Add("AshTome", 0xffb070, 0x605048, Cast.Gather, Mote.Smoke, Hit.Rise, S.Plume, 6f, "AshMote");
		Add("CauterizingBlade", 0xff9040, 0xc02010, Cast.Arc, Mote.Spark, Hit.Pillar, S.Blade, 0f, "CauterSwing", "MeteorShard");
		Add("TriMawFlamer", 0xffc040, 0xe83808, Cast.Fan, Mote.Smoke, Hit.Burst, S.Plume, 10f, "TriMawFlame");
		Add("ZmeyBroodStaff", 0xff7030, 0x80c040, Cast.Column, Mote.Spark, Hit.Cloud, S.Plume, 5f, "ZmeyBrood");
		Add("ChochinLantern", 0xffa850, 0xd83830, Cast.Flash, Mote.Glow, Hit.Cloud, S.Plume, 8f, "ChochinShot");
		Add("KarakasaParasol", 0xff80a0, 0xa8f0e8, Cast.Twin, Mote.Glow, Hit.Ring, S.Blade, 6f, "KarakasaGuard");
		Add("ProcessionBanner", 0xa8f0ff, 0xd8c070, Cast.Column, Mote.Ribbon, Hit.Burst, S.Taper, 4f, "ProcessionMarcher");
		Add("ProcessionBell", 0xd0fff0, 0x7080c8, Cast.Halo, Mote.Glow, Hit.Fork, S.Taper, 12f, "ProcessionWave");
	}
}
