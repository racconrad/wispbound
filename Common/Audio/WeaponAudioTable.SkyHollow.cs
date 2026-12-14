using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

public static partial class WeaponAudioTable
{
	static partial void RegisterSkyHollow() {
		// Dungeon
		Add("CharnelBellStaff", new WeaponSoundProfile {
			Use = Cue("CharnelU", SoundID.Item44, 0.50f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item35, 0.34f, -0.35f)),
			Launch = Cue("CharnelL", SoundID.NPCHit2, 0.24f, 0.15f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("CharnelI", SoundID.NPCHit2, 0.34f, -0.10f, 1, L(SoundID.NPCHit1, 0.22f, 0.10f))
		}, minion: ["MarrowHound"]);

		Add("GashadokuroSutra", new WeaponSoundProfile {
			Use = Cue("SutraU", SoundID.Item8, 0.48f, -0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit2, 0.32f, 0.20f)),
			Launch = Cue("SutraL", SoundID.Item103, 0.22f, 0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SutraI", SoundID.NPCHit2, 0.36f, 0.05f, 2, L(SoundID.Item10, 0.22f, -0.10f))
		}, primary: ["ChatteringSkull"], secondary: ["GashadokuroSkull"]);

		Add("OssuaryCleaver", new WeaponSoundProfile {
			Use = Cue("OssuaryU", SoundID.Item1, 0.52f, -0.22f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit2, 0.34f, -0.15f)),
			Launch = Cue("OssuaryL", SoundID.Item71, 0.28f, -0.10f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("OssuaryI", SoundID.NPCHit2, 0.40f, -0.20f, 2, L(SoundID.DD2_SkeletonHurt, 0.26f, -0.10f)),
			Special = Cue("OssuaryS", SoundID.NPCDeath2, 0.36f, 0.10f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true, KillSecondaryOnly = true
		}, primary: ["MarrowSlash"], secondary: ["AllyBoneShard"], burst: ["ReassembledBoneAlly"]);

		Add("RibcageRepeater", new WeaponSoundProfile {
			Use = Cue("RibcageU", SoundID.Item5, 0.52f, -0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.NPCHit2, 0.30f, 0.20f)),
			Launch = Cue("RibcageL", SoundID.Item39, 0.20f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("RibcageI", SoundID.NPCHit2, 0.36f, 0.10f, 2, L(SoundID.Dig, 0.22f, 0.20f))
		}, primary: ["MarrowBolt"]);

		// Hallow
		Add("FirebirdCenser", new WeaponSoundProfile {
			Use = Cue("FirebirdU", SoundID.Item43, 0.50f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.34f, 0.25f)),
			Launch = Cue("FirebirdL", SoundID.Item20, 0.24f, 0.30f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("FirebirdI", SoundID.Item45, 0.36f, 0.25f, 2, L(SoundID.NPCHit5, 0.24f, 0.20f)),
			Special = Cue("FirebirdS", SoundID.Item74, 0.34f, 0.35f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true
		}, primary: ["PlumeSpark"]);

		Add("PlumeSabre", new WeaponSoundProfile {
			Use = Cue("PlumeSabreU", SoundID.Item1, 0.50f, 0.25f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item156, 0.34f, 0.30f)),
			Launch = Cue("PlumeSabreL", SoundID.DD2_SonicBoomBladeSlash, 0.26f, 0.30f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("PlumeSabreI", SoundID.NPCHit5, 0.38f, 0.20f, 2, L(SoundID.NPCHit4, 0.24f, 0.20f)),
			Special = Cue("PlumeSabreS", SoundID.Item25, 0.34f, 0.40f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true
		}, primary: ["PlumeSlash"]);

		Add("QuillLongbow", new WeaponSoundProfile {
			Use = Cue("QuillBowU", SoundID.Item5, 0.52f, 0.22f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.32f, 0.28f)),
			Launch = Cue("QuillBowL", SoundID.DD2_PhantomPhoenixShot, 0.24f, 0.30f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("QuillBowI", SoundID.NPCHit5, 0.36f, 0.25f, 2, L(SoundID.Item27, 0.24f, 0.20f)),
			Special = Cue("QuillBowS", SoundID.Item29, 0.34f, 0.40f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true, CritSpecial = true
		}, primary: ["QuillArrow"]);

		Add("ZharPerchStaff", new WeaponSoundProfile {
			Use = Cue("ZharPerchU", SoundID.Item44, 0.50f, 0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Bird, 0.30f, 0.20f)),
			Launch = Cue("ZharPerchL", SoundID.Pixie, 0.20f, 0.35f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ZharPerchI", SoundID.Item20, 0.30f, 0.35f, 1, L(SoundID.NPCHit5, 0.22f, 0.25f))
		}, minion: ["ZharChick"]);

		// Hollow
		Add("KoshcheiNeedle", new WeaponSoundProfile {
			Use = Cue("KoshcheiU", SoundID.Item39, 0.44f, 0.35f, 0.08f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item1, 0.30f, 0.35f, max: 1)),
			Launch = Cue("KoshcheiL", SoundID.Item29, 0.28f, 0.30f, 0.08f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("KoshcheiI", SoundID.Tink, 0.34f, 0.45f, 1),
			Special = Cue("KoshcheiS", SoundID.Item104, 0.44f, 0.20f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item27, 0.32f, 0.35f, max: 1)),
			CritSpecial = true
		}, primary: ["NeedleStab"], secondary: ["NeedleWeakPoint"]);

		Add("NestedCasket", new WeaponSoundProfile {
			Use = Cue("CasketU", SoundID.Item44, 0.50f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Unlock, 0.34f, -0.20f)),
			Launch = Cue("CasketL", SoundID.Item8, 0.26f, -0.20f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("CasketI", SoundID.NPCHit52, 0.32f, -0.10f, 1)
		}, minion: ["CasketSentry"], secondary: ["CasketShade"]);

		Add("NestedCrossbow", new WeaponSoundProfile {
			Use = Cue("CrossbowU", SoundID.Item5, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item98, 0.32f, 0.10f)),
			Launch = Cue("CrossbowL", SoundID.Item39, 0.20f, 0.25f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("CrossbowI", SoundID.NPCHit2, 0.36f, 0.15f, 2, L(SoundID.Tink, 0.24f, 0.20f))
		}, primary: ["NestedBolt"]);

		Add("ReliquaryTome", new WeaponSoundProfile {
			Use = Cue("ReliquaryU", SoundID.Item8, 0.48f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item113, 0.32f, -0.15f)),
			Launch = Cue("ReliquaryL", SoundID.Item103, 0.24f, 0.05f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ReliquaryI", SoundID.NPCHit52, 0.36f, -0.10f, 2, L(SoundID.NPCHit54, 0.24f, -0.15f)),
			Special = Cue("ReliquaryS", SoundID.Item114, 0.42f, -0.20f, 0.08f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.NPCDeath6, 0.28f, -0.10f))
		}, primary: ["ReliquaryBolt"], secondary: ["ReliquaryCurse"], burst: ["ReliquaryBurst"]);

		// Sky
		Add("AlkonostLuteBlade", new WeaponSoundProfile {
			Use = Cue("AlkonostU", SoundID.Item26, 0.52f, 0.10f, 0.06f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item1, 0.34f, 0.15f)),
			Launch = Cue("AlkonostL", SoundID.Item162, 0.24f, 0.20f, 0.08f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("AlkonostI", SoundID.Item165, 0.36f, 0.15f, 2, L(SoundID.NPCHit5, 0.24f, 0.15f))
		}, primary: ["LullWave"]);

		Add("ChoraleLyre", new WeaponSoundProfile {
			Use = Cue("ChoraleU", SoundID.Item26, 0.52f, 0.25f, 0.06f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item161, 0.32f, 0.20f)),
			Launch = Cue("ChoraleL", SoundID.Item164, 0.22f, 0.20f, 0.08f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ChoraleI", SoundID.Item35, 0.34f, 0.30f, 2, L(SoundID.Item25, 0.24f, 0.25f))
		}, primary: ["ChoraleWave"]);

		Add("SirinHarpBow", new WeaponSoundProfile {
			Use = Cue("SirinBowU", SoundID.Item5, 0.50f, 0.15f, 0.06f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item163, 0.32f, -0.15f)),
			Launch = Cue("SirinBowL", SoundID.Item26, 0.24f, -0.30f, 0.08f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SirinBowI", SoundID.NPCHit54, 0.34f, 0.15f, 2, L(SoundID.Item35, 0.24f, -0.20f))
		}, primary: ["DirgeArrow"], secondary: ["SirinWispProj"]);

		Add("TwinSongStaff", new WeaponSoundProfile {
			Use = Cue("TwinSongU", SoundID.Item44, 0.50f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Bird, 0.30f, 0.10f)),
			Launch = Cue("TwinSongL", SoundID.Item162, 0.20f, 0.30f, 0.08f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("TwinSongI", SoundID.Item25, 0.30f, 0.35f, 1)
		}, minion: ["SongbirdDuo"], secondary: ["DuetNote"]);
	}
}
