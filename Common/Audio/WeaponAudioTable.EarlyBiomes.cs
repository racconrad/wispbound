using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

public static partial class WeaponAudioTable
{
	static partial void RegisterEarlyBiomes() {
		// Forest
		Add("DecoyBow", new WeaponSoundProfile {
			Use = Cue("DecoyBowU", SoundID.Item5, 0.52f, 0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.28f, 0.15f)),
			Launch = Cue("DecoyBowL", SoundID.Item106, 0.34f, 0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item25, 0.26f, 0.20f)),
			Impact = Imp("DecoyBowI", SoundID.Dig, 0.34f, 0.30f, 2, L(SoundID.NPCHit7, 0.24f, 0.20f)),
			Special = Cue("DecoyBowS", SoundID.Item62, 0.40f, 0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.NPCDeath7, 0.28f, 0.20f)),
			TileAudio = true
		}, secondary: ["DecoyLantern"], burst: ["DecoyBurst"]);

		Add("GuideStaff", new WeaponSoundProfile {
			Use = Cue("GuideStaffU", SoundID.Item44, 0.52f, 0.05f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.32f, -0.10f)),
			Launch = Cue("GuideStaffL", SoundID.Item8, 0.24f, 0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("GuideStaffI", SoundID.NPCHit7, 0.34f, 0.15f, 1, L(SoundID.Item25, 0.22f, 0.20f))
		}, minion: ["LanternBearer"]);

		Add("StrayingSickle", new WeaponSoundProfile {
			Use = Cue("StrayingU", SoundID.Item1, 0.50f, 0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item71, 0.32f, 0.35f)),
			Launch = Cue("StrayingL", SoundID.Item7, 0.24f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("StrayingI", SoundID.NPCHit1, 0.36f, 0.15f, 2, L(SoundID.Item156, 0.24f, 0.35f))
		}, secondary: ["StrayingSwing"]);

		Add("WaywardLantern", new WeaponSoundProfile {
			Use = Cue("WaywardU", SoundID.Item8, 0.48f, 0.25f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item24, 0.32f, 0.20f)),
			Impact = Imp("WaywardI", SoundID.NPCHit54, 0.34f, 0.20f, 1, L(SoundID.Item25, 0.22f, 0.25f)),
			Special = Cue("WaywardS", SoundID.Item72, 0.42f, 0.35f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item9, 0.28f, 0.30f))
		}, primary: ["WaywardWisp"]);

		// Caverns
		Add("EchoStaff", new WeaponSoundProfile {
			Use = Cue("EchoStaffU", SoundID.Item28, 0.50f, 0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item35, 0.34f, 0.20f)),
			Launch = Cue("EchoStaffL", SoundID.Item29, 0.26f, -0.10f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("EchoStaffI", SoundID.NPCHit5, 0.34f, 0.10f, 1, L(SoundID.Item27, 0.24f, 0.10f))
		}, primary: ["EchoRing"]);

		Add("KnockerCrewWhistle", new WeaponSoundProfile {
			Use = Cue("KnockerWhistleU", SoundID.Item2, 0.48f, 0.35f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item44, 0.38f, 0.10f)),
			Launch = Cue("KnockerWhistleL", SoundID.Tink, 0.28f, 0.15f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("KnockerWhistleI", SoundID.Tink, 0.32f, 0.25f, 1, L(SoundID.NPCHit2, 0.22f, 0.10f))
		}, minion: ["KnockerCrewMiner"]);

		Add("KnockerMaul", new WeaponSoundProfile {
			Use = Cue("KnockerMaulU", SoundID.DD2_MonkStaffSwing, 0.54f, -0.35f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item1, 0.38f, -0.40f)),
			Launch = Cue("KnockerMaulL", SoundID.Dig, 0.34f, -0.20f, 0.12f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.DeerclopsRubbleAttack, 0.28f, 0.20f)),
			Impact = Imp("KnockerMaulI", SoundID.DD2_MonkStaffGroundImpact, 0.44f, -0.20f, 2, L(SoundID.NPCHit2, 0.30f, -0.20f))
		}, secondary: ["MaulRock"]);

		Add("MinersLampBlaster", new WeaponSoundProfile {
			Use = Cue("LampBlasterU", SoundID.Item36, 0.56f, -0.15f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item38, 0.36f, -0.10f)),
			Launch = Cue("LampBlasterL", SoundID.Item41, 0.24f, 0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("LampBlasterI", SoundID.Tink, 0.34f, 0.30f, 1, L(SoundID.NPCHit4, 0.22f, 0.20f))
		}, primary: ["LampPellet"]);

		// Corruption
		Add("EvilEyeTome", new WeaponSoundProfile {
			Use = Cue("EvilEyeU", SoundID.Item8, 0.50f, -0.25f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item103, 0.36f, 0.10f)),
			Launch = Cue("EvilEyeL", SoundID.Item104, 0.26f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("EvilEyeI", SoundID.NPCHit52, 0.38f, 0.10f, 2, L(SoundID.NPCHit1, 0.24f, -0.15f))
		}, primary: ["EvilEyeOrb"], secondary: ["LikhoHexBolt"]);

		Add("JinxMusket", new WeaponSoundProfile {
			Use = Cue("JinxMusketU", SoundID.Item11, 0.56f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item40, 0.36f, -0.10f)),
			Launch = Cue("JinxMusketL", SoundID.Item104, 0.22f, 0.10f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("JinxMusketI", SoundID.NPCHit2, 0.38f, -0.15f, 2, L(SoundID.Item10, 0.24f, -0.20f)),
			Special = Cue("JinxMusketS", SoundID.Tink, 0.34f, -0.25f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item103, 0.24f, 0.25f)),
			CritSpecial = true, TileAudio = true
		}, primary: ["JinxSlug"]);

		Add("LikhoCleaver", new WeaponSoundProfile {
			Use = Cue("LikhoCleaverU", SoundID.Item1, 0.52f, -0.18f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item71, 0.34f, -0.15f)),
			Impact = Imp("LikhoCleaverI", SoundID.NPCHit1, 0.40f, -0.20f, 2, L(SoundID.NPCHit2, 0.26f, -0.10f)),
			Special = Cue("LikhoCleaverS", SoundID.Item104, 0.46f, -0.10f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.DD2_GhastlyGlaivePierce, 0.34f, 0.10f)),
			CritSpecial = true
		});

		Add("LikhoGazeStaff", new WeaponSoundProfile {
			Use = Cue("LikhoGazeU", SoundID.Item44, 0.52f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item103, 0.36f, -0.10f)),
			Launch = Cue("LikhoGazeL", SoundID.Item17, 0.22f, -0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("LikhoGazeI", SoundID.NPCHit52, 0.32f, 0.05f, 1)
		}, minion: ["LikhoFamiliar"], secondary: ["LikhoHexBolt"]);

		// Crimson
		Add("LeechRevolver", new WeaponSoundProfile {
			Use = Cue("LeechRevU", SoundID.Item41, 0.54f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item11, 0.32f, 0.20f)),
			Launch = Cue("LeechRevL", SoundID.Item39, 0.20f, 0.25f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("LeechRevI", SoundID.NPCHit18, 0.38f, 0.15f, 2, L(SoundID.NPCHit1, 0.24f, 0.10f)),
			Special = Cue("LeechRevS", SoundID.NPCDeath1, 0.34f, 0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			CritSpecial = true
		}, primary: ["VampiricRound"]);

		Add("SanguineChalice", new WeaponSoundProfile {
			Use = Cue("ChaliceU", SoundID.Item21, 0.50f, -0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.SplashWeak, 0.36f, -0.20f)),
			Launch = Cue("ChaliceL", SoundID.Drip, 0.24f, 0.20f, 0.14f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ChaliceI", SoundID.NPCHit18, 0.36f, 0.10f, 2, L(SoundID.Item17, 0.24f, -0.10f))
		}, primary: ["BloodTitheBolt"]);

		Add("UpirSaber", new WeaponSoundProfile {
			Use = Cue("UpirSaberU", SoundID.Item1, 0.50f, 0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item156, 0.34f, 0.25f)),
			Impact = Imp("UpirSaberI", SoundID.NPCHit18, 0.38f, 0.05f, 2, L(SoundID.NPCHit1, 0.26f, 0.15f)),
			Special = Cue("UpirSaberS", SoundID.Item21, 0.36f, 0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			CritSpecial = true
		}, secondary: ["UpirSwing"]);

		Add("UpirSwarmStaff", new WeaponSoundProfile {
			Use = Cue("UpirSwarmU", SoundID.Item44, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCDeath4, 0.32f, 0.35f)),
			Launch = Cue("UpirSwarmL", SoundID.Item32, 0.20f, 0.30f, 0.14f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("UpirSwarmI", SoundID.NPCHit1, 0.30f, 0.25f, 1)
		}, minion: ["UpirBatling"]);

		// Desert
		Add("Hourglass", new WeaponSoundProfile {
			Use = Cue("HourglassU", SoundID.Item8, 0.48f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.34f, 0.10f)),
			Launch = Cue("HourglassL", SoundID.Item29, 0.24f, 0.10f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("HourglassI", SoundID.Dig, 0.34f, 0.20f, 2, L(SoundID.NPCHit5, 0.24f, 0.15f)),
			Special = Cue("HourglassS", SoundID.Shimmer1, 0.38f, 0.25f, 0.08f, 1, SoundLimitBehavior.IgnoreNew),
			CritSpecial = true
		}, primary: ["HourglassPulse"]);

		Add("MirageBow", new WeaponSoundProfile {
			Use = Cue("MirageBowU", SoundID.Item5, 0.52f, 0.18f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Shimmer1, 0.30f, 0.35f)),
			Launch = Cue("MirageBowL", SoundID.Item39, 0.20f, 0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("MirageBowI", SoundID.NPCHit25, 0.36f, 0.20f, 2, L(SoundID.Dig, 0.22f, 0.35f))
		});

		Add("NoonSickle", new WeaponSoundProfile {
			Use = Cue("NoonSickleU", SoundID.Item1, 0.50f, 0.25f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item116, 0.32f, 0.25f)),
			Launch = Cue("NoonSickleL", SoundID.Item73, 0.24f, 0.35f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("NoonSickleI", SoundID.NPCHit4, 0.36f, 0.25f, 2, L(SoundID.Item20, 0.24f, 0.30f))
		}, primary: ["HeatShimmerWave"]);

		Add("ScarabLantern", new WeaponSoundProfile {
			Use = Cue("ScarabLanternU", SoundID.Item44, 0.50f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit25, 0.34f, 0.15f)),
			Launch = Cue("ScarabLanternL", SoundID.Item32, 0.20f, 0.45f, 0.14f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ScarabLanternI", SoundID.NPCHit25, 0.32f, 0.20f, 1, L(SoundID.Tink, 0.22f, 0.30f))
		}, minion: ["ScarabMinion"]);
	}
}
