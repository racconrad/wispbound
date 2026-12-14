using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

public static partial class WeaponAudioTable
{
	static partial void RegisterNatureBiomes() {
		// Jungle
		Add("KodamaColonyStaff", new WeaponSoundProfile {
			Use = Cue("KodamaColU", SoundID.Item44, 0.50f, 0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item35, 0.34f, 0.55f)),
			Launch = Cue("KodamaColL", SoundID.Grass, 0.24f, 0.25f, 0.14f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("KodamaColI", SoundID.NPCHit7, 0.32f, 0.35f, 1)
		}, minion: ["KodamaSprite"]);

		Add("KodamaRattle", new WeaponSoundProfile {
			Use = Cue("KodamaRatU", SoundID.Item35, 0.48f, 0.45f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit7, 0.30f, 0.35f)),
			Launch = Cue("KodamaRatL", SoundID.Item7, 0.22f, 0.20f, 0.14f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("KodamaRatI", SoundID.NPCHit7, 0.36f, 0.25f, 2, L(SoundID.Tink, 0.22f, 0.40f))
		}, primary: ["KodamaRattleHead"]);

		Add("RootBlade", new WeaponSoundProfile {
			Use = Cue("RootBladeU", SoundID.Item1, 0.52f, -0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.34f, -0.15f)),
			Launch = Cue("RootBladeL", SoundID.Grass, 0.32f, -0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item17, 0.24f, -0.20f)),
			Impact = Imp("RootBladeI", SoundID.NPCHit7, 0.40f, -0.15f, 2, L(SoundID.Dig, 0.26f, -0.10f))
		}, secondary: ["RootSnare"]);

		Add("SeedSpitter", new WeaponSoundProfile {
			Use = Cue("SeedSpitU", SoundID.Item63, 0.52f, 0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item17, 0.30f, 0.20f)),
			Launch = Cue("SeedSpitL", SoundID.Item39, 0.20f, 0.25f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SeedSpitI", SoundID.NPCHit7, 0.34f, 0.25f, 2),
			Special = Cue("SeedSpitS", SoundID.Grass, 0.38f, 0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item10, 0.24f, -0.15f)),
			TileAudio = true
		}, primary: ["VineBridgeSeed"], burst: ["VineBridge"]);

		// Mire
		Add("FogPitcher", new WeaponSoundProfile {
			Use = Cue("FogPitchU", SoundID.Item21, 0.50f, -0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item106, 0.34f, 0.05f)),
			Launch = Cue("FogPitchL", SoundID.SplashWeak, 0.28f, -0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("FogPitchI", SoundID.NPCHit13, 0.32f, -0.10f, 1)
		}, primary: ["FogBank"]);

		Add("MillwheelRod", new WeaponSoundProfile {
			Use = Cue("MillwheelU", SoundID.Item44, 0.50f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit11, 0.34f, -0.10f)),
			Launch = Cue("MillwheelL", SoundID.Item63, 0.28f, -0.20f, 0.12f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.SplashWeak, 0.22f, -0.10f)),
			Impact = Imp("MillwheelI", SoundID.NPCHit13, 0.32f, 0.10f, 1, L(SoundID.Item17, 0.22f, -0.10f))
		}, minion: ["MillwheelSentry"], secondary: ["MillwheelPod"]);

		Add("ReedBlowpipe", new WeaponSoundProfile {
			Use = Cue("ReedBlowU", SoundID.Item63, 0.52f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item42, 0.32f, 0.10f)),
			Launch = Cue("ReedBlowL", SoundID.Item39, 0.20f, 0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ReedBlowI", SoundID.NPCHit1, 0.34f, 0.15f, 2, L(SoundID.Item17, 0.24f, 0.10f)),
			Special = Cue("ReedBlowS", SoundID.NPCDeath1, 0.34f, 0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true, KillSecondaryOnly = true
		}, primary: ["ReedDart"], secondary: ["ReedSporeBud"]);

		Add("SluiceHook", new WeaponSoundProfile {
			Use = Cue("SluiceHookU", SoundID.Item1, 0.46f, -0.25f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Tink, 0.30f, -0.30f)),
			Launch = Cue("SluiceHookL", SoundID.DD2_MonkStaffSwing, 0.42f, 0.10f, 0.10f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Splash, 0.30f, 0.10f)),
			Impact = Imp("SluiceHookI", SoundID.NPCHit4, 0.40f, -0.20f, 2, L(SoundID.SplashWeak, 0.28f, -0.10f)),
			Special = Cue("SluiceHookS", SoundID.Item84, 0.44f, 0.15f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item21, 0.28f, 0.20f))
		}, primary: ["SluiceHookHead"], burst: ["SluiceWave"]);

		// Mushroom
		Add("ChronoCleaver", new WeaponSoundProfile {
			Use = Cue("ChronoClU", SoundID.Item1, 0.50f, 0.18f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item71, 0.32f, 0.25f)),
			Impact = Imp("ChronoClI", SoundID.NPCHit3, 0.38f, 0.20f, 2, L(SoundID.NPCHit4, 0.24f, 0.15f)),
			Special = Cue("ChronoClS", SoundID.Item29, 0.38f, 0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item106, 0.26f, 0.15f)),
			CritSpecial = true
		}, burst: ["FairyRingZone"]);

		Add("HourcapTome", new WeaponSoundProfile {
			Use = Cue("HourcapU", SoundID.Item8, 0.48f, 0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item106, 0.34f, 0.10f)),
			Launch = Cue("HourcapL", SoundID.Item25, 0.22f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("HourcapI", SoundID.NPCHit3, 0.34f, 0.10f, 2, L(SoundID.Item17, 0.22f, 0.20f)),
			Special = Cue("HourcapS", SoundID.Item105, 0.38f, 0.25f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.NPCDeath1, 0.24f, 0.15f))
		}, primary: ["ChronoSporeOrb"]);

		Add("SporeRingBow", new WeaponSoundProfile {
			Use = Cue("SporeRingU", SoundID.Item5, 0.52f, 0.05f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item17, 0.28f, 0.15f)),
			Launch = Cue("SporeRingL", SoundID.Item39, 0.20f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SporeRingI", SoundID.NPCHit3, 0.34f, 0.15f, 2, L(SoundID.Dig, 0.22f, 0.25f)),
			Special = Cue("SporeRingS", SoundID.Item29, 0.34f, 0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Grass, 0.22f, 0.15f))
		}, primary: ["RingSporeArrow"]);

		Add("ToadstoolDialStaff", new WeaponSoundProfile {
			Use = Cue("ToadstoolU", SoundID.Item44, 0.50f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.34f, 0.20f)),
			Launch = Cue("ToadstoolL", SoundID.Item9, 0.22f, 0.25f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ToadstoolI", SoundID.NPCHit3, 0.30f, 0.25f, 1)
		}, minion: ["RingSprite"]);

		// Ocean
		Add("AnchorFlail", new WeaponSoundProfile {
			Use = Cue("AnchorU", SoundID.Item1, 0.48f, -0.40f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Tink, 0.30f, -0.45f)),
			Launch = Cue("AnchorL", SoundID.DD2_MonkStaffSwing, 0.42f, -0.30f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item19, 0.30f, -0.15f)),
			Impact = Imp("AnchorI", SoundID.DD2_MonkStaffGroundImpact, 0.44f, -0.25f, 1, L(SoundID.NPCHit4, 0.28f, -0.30f)),
			Special = Cue("AnchorS", SoundID.Item69, 0.38f, -0.25f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			TileAudio = true
		}, primary: ["AnchorFlailProj"]);

		Add("DrownedSailorBell", new WeaponSoundProfile {
			Use = Cue("SailorBellU", SoundID.Item35, 0.50f, -0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Splash, 0.32f, -0.20f)),
			Launch = Cue("SailorBellL", SoundID.Item21, 0.26f, -0.25f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SailorBellI", SoundID.NPCHit13, 0.32f, -0.25f, 1, L(SoundID.Tink, 0.20f, -0.35f))
		}, minion: ["DrownedSailor"]);

		Add("TetheredHarpoon", new WeaponSoundProfile {
			Use = Cue("HarpoonU", SoundID.Item10, 0.52f, -0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item11, 0.30f, -0.35f)),
			Launch = Cue("HarpoonL", SoundID.Item39, 0.25f, -0.20f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("HarpoonI", SoundID.NPCHit4, 0.38f, -0.15f, 2, L(SoundID.Tink, 0.26f, -0.20f)),
			Special = Cue("HarpoonS", SoundID.Tink, 0.32f, -0.30f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			TileAudio = true
		}, primary: ["HarpoonHead"]);

		Add("TideLadle", new WeaponSoundProfile {
			Use = Cue("TideLadleU", SoundID.Splash, 0.50f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item84, 0.34f, 0.10f)),
			Launch = Cue("TideLadleL", SoundID.Item13, 0.26f, 0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("TideLadleI", SoundID.SplashWeak, 0.36f, 0.05f, 1, L(SoundID.NPCHit13, 0.24f, 0.10f)),
			TileAudio = true
		}, primary: ["TideFlood"]);

		// Snow
		Add("IcicleSling", new WeaponSoundProfile {
			Use = Cue("IcicleSlingU", SoundID.Item1, 0.48f, 0.30f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item28, 0.34f, 0.25f)),
			Launch = Cue("IcicleSlingL", SoundID.Item39, 0.22f, 0.35f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("IcicleSlingI", SoundID.Item27, 0.36f, 0.35f, 2, L(SoundID.NPCHit5, 0.24f, 0.20f)),
			Special = Cue("IcicleSlingS", SoundID.Shatter, 0.32f, 0.30f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true
		}, primary: ["IcicleDrop"]);

		Add("MorozkoStaff", new WeaponSoundProfile {
			Use = Cue("MorozkoU", SoundID.Item1, 0.50f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item28, 0.34f, 0.10f)),
			Impact = Imp("MorozkoI", SoundID.Item27, 0.38f, 0.15f, 2, L(SoundID.NPCHit5, 0.26f, 0.10f)),
			Special = Cue("MorozkoS", SoundID.NPCDeath15, 0.40f, 0.10f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item107, 0.28f, 0.20f)),
			KillSpecial = true, CritSpecial = true
		}, burst: ["FrostRime"]);

		Add("SnowMaidenStaff", new WeaponSoundProfile {
			Use = Cue("SnowMaidenU", SoundID.Item44, 0.50f, 0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item28, 0.34f, 0.30f)),
			Launch = Cue("SnowMaidenL", SoundID.Item1, 0.20f, 0.40f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SnowMaidenI", SoundID.Item27, 0.32f, 0.25f, 1),
			Special = Cue("SnowMaidenS", SoundID.Item120, 0.32f, 0.30f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true, KillSecondaryOnly = true
		}, minion: ["SpectralFae"]);

		Add("YukiBreath", new WeaponSoundProfile {
			Use = Cue("YukiBreathU", SoundID.Item34, 0.40f, 0.40f, 0.12f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item24, 0.24f, 0.45f, max: 1)),
			Impact = Imp("YukiBreathI", SoundID.Item27, 0.26f, 0.45f, 1)
		}, primary: ["YukiPuff"]);
	}
}
