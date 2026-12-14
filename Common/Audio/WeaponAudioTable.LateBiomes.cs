using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

public static partial class WeaponAudioTable
{
	static partial void RegisterLateBiomes() {
		// Geode
		Add("MasterChisel", new WeaponSoundProfile {
			Use = Cue("ChiselU", SoundID.Item1, 0.48f, 0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Tink, 0.34f, 0.35f)),
			Launch = Cue("ChiselL", SoundID.Item27, 0.24f, 0.40f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ChiselI", SoundID.Tink, 0.38f, 0.25f, 2, L(SoundID.NPCHit5, 0.26f, 0.15f)),
			Special = Cue("ChiselS", SoundID.Item110, 0.36f, 0.30f, 0.10f, 1, SoundLimitBehavior.IgnoreNew)
		}, secondary: ["ChiselFacets", "ChiselShrapnel"]);

		Add("PolishingLens", new WeaponSoundProfile {
			Use = Cue("LensU", SoundID.Item13, 0.44f, 0.35f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.30f, 0.30f, max: 1)),
			Launch = Cue("LensL", SoundID.Item132, 0.24f, 0.35f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("LensI", SoundID.Item27, 0.28f, 0.40f, 1),
			Special = Cue("LensS", SoundID.Item15, 0.26f, 0.40f, 0.08f, 1, SoundLimitBehavior.IgnoreNew)
		}, primary: ["LensBeam"], secondary: ["LensSpectrum"]);

		Add("PrismRock", new WeaponSoundProfile {
			Use = Cue("PrismSlingU", SoundID.Item1, 0.50f, 0.30f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item39, 0.28f, 0.25f)),
			Launch = Cue("PrismSlingL", SoundID.Item7, 0.22f, 0.35f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("PrismSlingI", SoundID.NPCHit5, 0.36f, 0.30f, 2, L(SoundID.Tink, 0.26f, 0.35f)),
			Special = Cue("PrismSlingS", SoundID.Item25, 0.40f, 0.25f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.28f, 0.35f)),
			TileAudio = true
		}, primary: ["PrismPebble"], burst: ["SlingPrism"]);

		Add("StoneflowerScepter", new WeaponSoundProfile {
			Use = Cue("StoneflowerU", SoundID.Item44, 0.50f, 0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.34f, 0.15f)),
			Launch = Cue("StoneflowerL", SoundID.Item25, 0.22f, 0.30f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("StoneflowerI", SoundID.NPCHit5, 0.32f, 0.20f, 1, L(SoundID.Tink, 0.22f, 0.25f))
		}, minion: ["StoneflowerPetal"]);

		// Storm
		Add("GroundCoil", new WeaponSoundProfile {
			Use = Cue("GroundCoilU", SoundID.Item93, 0.52f, -0.05f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.DD2_LightningBugZap, 0.34f, 0.10f)),
			Launch = Cue("GroundCoilL", SoundID.Item92, 0.28f, 0.20f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("GroundCoilI", SoundID.DD2_LightningAuraZap, 0.36f, 0.15f, 2),
			Special = Cue("GroundCoilS", SoundID.Item15, 0.30f, 0.50f, 0.08f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item93, 0.22f, 0.40f, max: 1))
		}, primary: ["GroundArc"]);

		Add("KamaitachiSickle", new WeaponSoundProfile {
			Use = Cue("KamaitachiU", SoundID.Item1, 0.50f, 0.28f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item71, 0.32f, 0.30f)),
			Launch = Cue("KamaitachiL", SoundID.DD2_WyvernDiveDown, 0.26f, 0.35f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("KamaitachiI", SoundID.NPCHit4, 0.38f, 0.30f, 2, L(SoundID.DD2_LightningBugZap, 0.24f, 0.25f)),
			Special = Cue("KamaitachiS", SoundID.Item116, 0.44f, 0.25f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Thunder, 0.30f, 0.35f))
		}, burst: ["KamaitachiCut"]);

		Add("LightningRod", new WeaponSoundProfile {
			Use = Cue("LightningRodU", SoundID.Item11, 0.52f, 0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item93, 0.32f, 0.25f)),
			Launch = Cue("LightningRodL", SoundID.DD2_LightningAuraZap, 0.26f, 0.25f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("LightningRodI", SoundID.Tink, 0.36f, 0.35f, 2, L(SoundID.DD2_LightningBugZap, 0.26f, 0.20f)),
			Special = Cue("LightningRodS", SoundID.Item125, 0.34f, 0.30f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			CritSpecial = true, TileAudio = true
		}, primary: ["LightningRodShot"], secondary: ["RodArc"]);

		Add("RaijuStaff", new WeaponSoundProfile {
			Use = Cue("RaijuU", SoundID.Item44, 0.50f, -0.05f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.DeerclopsScream, 0.28f, 0.35f)),
			Launch = Cue("RaijuL", SoundID.DD2_LightningBugZap, 0.26f, 0.30f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("RaijuI", SoundID.NPCHit1, 0.30f, 0.20f, 1, L(SoundID.DD2_LightningAuraZap, 0.22f, 0.20f)),
			Special = Cue("RaijuS", SoundID.Thunder, 0.44f, 0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew)
		}, minion: ["RaijuMinion"], burst: ["RaijuStrike"]);

		// Underworld
		Add("AshTome", new WeaponSoundProfile {
			Use = Cue("AshTomeU", SoundID.Item20, 0.50f, -0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item45, 0.32f, -0.10f)),
			Launch = Cue("AshTomeL", SoundID.Item34, 0.22f, -0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("AshTomeI", SoundID.NPCHit3, 0.34f, -0.20f, 2, L(SoundID.Item20, 0.22f, 0.10f)),
			Special = Cue("AshTomeS", SoundID.Item14, 0.46f, -0.15f, 0.10f, 2, SoundLimitBehavior.IgnoreNew, L(SoundID.Item74, 0.32f, -0.10f)),
			TileAudio = true
		}, primary: ["AshMote"], burst: ["AshEruption"]);

		Add("CauterizingBlade", new WeaponSoundProfile {
			Use = Cue("CauterizeU", SoundID.Item1, 0.52f, -0.25f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item20, 0.34f, -0.20f)),
			Impact = Imp("CauterizeI", SoundID.Item45, 0.40f, -0.15f, 2, L(SoundID.NPCHit4, 0.28f, -0.20f))
		}, secondary: ["CauterSwing", "MeteorShard"]);

		Add("TriMawFlamer", new WeaponSoundProfile {
			Use = Cue("TriMawU", SoundID.Item34, 0.48f, -0.15f, 0.10f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.DD2_BetsyFlameBreath, 0.30f, -0.10f, max: 1)),
			Impact = Imp("TriMawI", SoundID.Item20, 0.30f, 0.15f, 1)
		}, primary: ["TriMawFlame"]);

		Add("ZmeyBroodStaff", new WeaponSoundProfile {
			Use = Cue("ZmeyBroodU", SoundID.Item44, 0.50f, -0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.DD2_BetsySummon, 0.30f, 0.15f)),
			Launch = Cue("ZmeyBroodL", SoundID.DD2_FlameburstTowerShot, 0.24f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ZmeyBroodI", SoundID.Item20, 0.30f, 0.20f, 1)
		}, minion: ["ZmeyBrood"], secondary: ["BroodFlame"]);

		// Veil
		Add("ChochinLantern", new WeaponSoundProfile {
			Use = Cue("ChochinU", SoundID.Item5, 0.50f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item24, 0.30f, 0.15f)),
			Launch = Cue("ChochinL", SoundID.Item93, 0.20f, 0.35f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ChochinI", SoundID.NPCHit54, 0.34f, 0.10f, 2, L(SoundID.Item20, 0.22f, 0.25f))
		}, primary: ["ChochinShot"], secondary: ["ChochinArc"]);

		Add("KarakasaParasol", new WeaponSoundProfile {
			Use = Cue("KarakasaU", SoundID.Item1, 0.48f, 0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item7, 0.32f, 0.15f)),
			Impact = Imp("KarakasaI", SoundID.NPCHit7, 0.38f, 0.20f, 2, L(SoundID.NPCHit1, 0.24f, 0.10f)),
			Special = Cue("KarakasaS", SoundID.Item152, 0.46f, 0.25f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item1, 0.32f, -0.15f))
		}, primary: ["KarakasaGuard"]);

		Add("ProcessionBanner", new WeaponSoundProfile {
			Use = Cue("BannerU", SoundID.Item44, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.DrumTamaSnare, 0.32f, -0.10f)),
			Launch = Cue("BannerL", SoundID.Item64, 0.22f, 0.15f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("BannerI", SoundID.NPCHit4, 0.32f, 0.10f, 1, L(SoundID.NPCHit54, 0.22f, 0.10f))
		}, minion: ["ProcessionMarcher"], secondary: ["ProcessionSpear"]);

		Add("ProcessionBell", new WeaponSoundProfile {
			Use = Cue("ProcBellU", SoundID.Item35, 0.52f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item163, 0.32f, -0.20f)),
			Launch = Cue("ProcBellL", SoundID.Item166, 0.26f, -0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ProcBellI", SoundID.NPCHit54, 0.34f, -0.15f, 1, L(SoundID.Tink, 0.22f, -0.30f))
		}, primary: ["ProcessionWave"]);
	}
}
