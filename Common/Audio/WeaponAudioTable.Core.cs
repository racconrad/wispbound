using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

public static partial class WeaponAudioTable
{
	static partial void RegisterCore() {
		Add("BloomcapLauncher", new WeaponSoundProfile {
			Use = Cue("BloomcapU", SoundID.Item61, 0.56f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item106, 0.36f, 0.20f)),
			Launch = Cue("BloomcapL", SoundID.Item17, 0.28f, 0.10f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("BloomcapI", SoundID.NPCHit3, 0.38f, 0.15f, 2, L(SoundID.Grass, 0.24f, 0.10f)),
			Special = Cue("BloomcapS", SoundID.NPCDeath1, 0.44f, 0.20f, 0.12f, 2, SoundLimitBehavior.IgnoreNew, L(SoundID.Item17, 0.30f, -0.20f)),
			KillSpecial = true
		}, primary: ["SporePod"], impactOnly: ["FriendlySporeCloud"]);

		Add("BogLash", new WeaponSoundProfile {
			Use = Cue("BogLashU", SoundID.Item152, 0.54f, -0.15f, 0.10f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.34f, -0.20f)),
			Impact = Imp("BogLashI", SoundID.Item153, 0.44f, -0.10f, 1, L(SoundID.SplashWeak, 0.26f, 0.15f, max: 1))
		}, primary: ["BogLashWhip"]);

		Add("CadejoSpiritStaff", new WeaponSoundProfile {
			Use = Cue("CadejoU", SoundID.AbigailCry, 0.46f, -0.35f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item8, 0.40f, -0.15f)),
			Launch = Cue("CadejoL", SoundID.Item24, 0.28f, 0.10f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("CadejoI", SoundID.NPCHit54, 0.38f, -0.15f, 2, L(SoundID.NPCHit1, 0.24f, 0.20f))
		}, primary: ["CadejoSpirit"]);

		Add("CloudCaller", new WeaponSoundProfile {
			Use = Cue("CloudU", SoundID.Item44, 0.52f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item24, 0.36f, 0.35f)),
			Launch = Cue("CloudL", SoundID.Item93, 0.28f, 0.25f, 0.14f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("CloudI", SoundID.DD2_LightningBugZap, 0.34f, 0.20f, 1)
		}, minion: ["StormCloud"], secondary: ["StaticBoltSummon"]);

		Add("DeepSong", new WeaponSoundProfile {
			Use = Cue("DeepSongU", SoundID.Item20, 0.52f, -0.35f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.GuitarEm, 0.38f, -0.55f)),
			Launch = Cue("DeepSongL", SoundID.Item117, 0.26f, -0.30f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("DeepSongI", SoundID.NPCHit52, 0.40f, -0.25f, 2, L(SoundID.Item104, 0.24f, -0.40f))
		}, primary: ["DeepNote"]);

		Add("FacetYoyo", new WeaponSoundProfile {
			Use = Cue("FacetU", SoundID.Item1, 0.46f, 0.30f, 0.10f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.30f, 0.45f)),
			Impact = Imp("FacetI", SoundID.Item27, 0.36f, 0.35f, 1, L(SoundID.Tink, 0.28f, 0.40f, max: 1)),
			Special = Cue("FacetS", SoundID.Item110, 0.38f, 0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew)
		}, primary: ["FacetYoyoProj"]);

		Add("FaeMoteWand", new WeaponSoundProfile {
			Use = Cue("FaeMoteU", SoundID.Item8, 0.48f, 0.35f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.38f, 0.40f)),
			Launch = Cue("FaeMoteL", SoundID.Pixie, 0.22f, 0.30f, 0.14f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("FaeMoteI", SoundID.Item29, 0.36f, 0.35f, 2),
			Special = Cue("FaeMoteS", SoundID.Item25, 0.32f, 0.50f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true, TileAudio = true
		}, primary: ["FaeMote"]);

		Add("MoonhoundBlade", new WeaponSoundProfile {
			Use = Cue("MoonhoundU", SoundID.Item1, 0.50f, 0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item71, 0.36f, 0.20f)),
			Launch = Cue("MoonhoundL", SoundID.DD2_SonicBoomBladeSlash, 0.30f, 0.25f, 0.10f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("MoonhoundI", SoundID.NPCHit54, 0.38f, 0.15f, 2, L(SoundID.NPCHit4, 0.26f, 0.25f))
		}, primary: ["CrescentWave"]);

		Add("SerpentCoilTome", new WeaponSoundProfile {
			Use = Cue("SerpentU", SoundID.Item20, 0.48f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item17, 0.34f, -0.20f)),
			Launch = Cue("SerpentL", SoundID.Item106, 0.26f, 0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("SerpentI", SoundID.NPCHit1, 0.36f, 0.20f, 2, L(SoundID.Item17, 0.24f, 0.25f))
		}, primary: ["SerpentCoil"]);

		Add("ShardCaster", new WeaponSoundProfile {
			Use = Cue("ShardCasterU", SoundID.Item8, 0.48f, 0.30f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item43, 0.36f, 0.25f)),
			Launch = Cue("ShardCasterL", SoundID.Item27, 0.26f, 0.30f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ShardCasterI", SoundID.Item30, 0.36f, 0.25f, 2, L(SoundID.NPCHit5, 0.24f, 0.20f))
		}, primary: ["ShardBurst"]);

		Add("SpiritRiftScepter", new WeaponSoundProfile {
			Use = Cue("SpiritRiftU", SoundID.Item117, 0.52f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item103, 0.36f, -0.15f)),
			Launch = Cue("SpiritRiftL", SoundID.DD2_EtherianPortalOpen, 0.35f, 0.20f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest),
			Impact = Imp("SpiritRiftI", SoundID.NPCHit54, 0.32f, -0.20f, 1),
			Special = Cue("SpiritRiftS", SoundID.Item114, 0.42f, 0.15f, 0.08f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.NPCDeath6, 0.28f, 0.10f)),
			KillSpecial = true
		}, primary: ["SpiritRift"]);

		Add("Thunderfork", new WeaponSoundProfile {
			Use = Cue("ThunderforkU", SoundID.DD2_SkyDragonsFurySwing, 0.50f, 0.15f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item93, 0.36f, 0.10f)),
			Launch = Cue("ThunderforkL", SoundID.Item92, 0.30f, 0.25f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("ThunderforkI", SoundID.DD2_LightningBugZap, 0.40f, 0.15f, 2, L(SoundID.NPCHit4, 0.26f, 0.10f))
		}, primary: ["ThunderforkProj"], secondary: ["StaticBolt"]);

		Add("VoidReaver", new WeaponSoundProfile {
			Use = Cue("VoidReaverU", SoundID.Item71, 0.52f, -0.25f, 0.10f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item1, 0.38f, -0.20f)),
			Launch = Cue("VoidReaverL", SoundID.DD2_GhastlyGlaivePierce, 0.32f, -0.15f, 0.10f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("VoidReaverI", SoundID.NPCHit52, 0.40f, -0.15f, 2, L(SoundID.Item130, 0.26f, -0.20f))
		}, primary: ["VoidReaverProj"]);

		Add("HollowCrownBow", new WeaponSoundProfile {
			Use = Cue("CrownBowU", SoundID.Item5, 0.50f, -0.20f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item8, 0.26f, -0.30f)),
			Impact = Imp("CrownBowI", SoundID.NPCHit52, 0.34f, -0.10f, 2, L(SoundID.Tink, 0.24f, -0.20f))
		}, primary: ["CrownBolt"]);

		Add("GauntletScepter", new WeaponSoundProfile {
			Use = Cue("GauntletU", SoundID.Item44, 0.50f, -0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Tink, 0.34f, -0.50f)),
			Impact = Imp("GauntletI", SoundID.NPCHit4, 0.34f, -0.20f, 2, L(SoundID.Tink, 0.24f, -0.40f))
		}, minion: ["GauntletMinion"]);

		Add("WhisperBow", new WeaponSoundProfile {
			Use = Cue("WhisperU", SoundID.Item5, 0.52f, 0.25f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item24, 0.30f, 0.25f)),
			Launch = Cue("WhisperL", SoundID.Item39, 0.22f, 0.35f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("WhisperI", SoundID.NPCHit54, 0.36f, 0.30f, 2, L(SoundID.Dig, 0.22f, 0.40f)),
			Special = Cue("WhisperS", SoundID.NPCDeath7, 0.30f, 0.35f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			KillSpecial = true
		}, primary: ["SpiritArrow"]);

		Add("WispLanternStaff", new WeaponSoundProfile {
			Use = Cue("WispLanternU", SoundID.Item44, 0.52f, 0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.36f, 0.15f)),
			Launch = Cue("WispLanternL", SoundID.Item9, 0.26f, 0.30f, 0.12f, 2, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("WispLanternI", SoundID.NPCHit54, 0.32f, 0.25f, 1)
		}, minion: ["WispMinion"]);

		Add("PilgrimBlade", new WeaponSoundProfile {
			Use = Cue("PilgrimBladeU", SoundID.Item1, 0.52f, 0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item45, 0.20f, 0.40f)),
			Impact = Imp("PilgrimBladeI", SoundID.NPCHit4, 0.40f, 0.05f, 2, L(SoundID.NPCHit54, 0.30f, 0.20f))
		});

		Add("VowBow", new WeaponSoundProfile {
			Use = Cue("VowBowU", SoundID.Item5, 0.55f, 0.05f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item8, 0.20f, 0.35f)),
			Impact = Imp("VowBowI", SoundID.NPCHit54, 0.30f, 0.25f, 2, L(SoundID.Dig, 0.22f, 0.30f))
		}, primary: ["VowArrow"]);

		Add("BeadWhip", new WeaponSoundProfile {
			Use = Cue("BeadWhipU", SoundID.Item152, 0.55f, 0.05f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest),
			Impact = Imp("BeadWhipI", SoundID.NPCHit4, 0.35f, 0.35f, 2, L(SoundID.Dig, 0.25f, 0.50f))
		}, primary: ["BeadWhipLash"]);

		Add("WispiteSword", new WeaponSoundProfile {
			Use = Cue("WispiteSwordU", SoundID.Item1, 0.50f, 0.22f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item15, 0.30f, 0.35f)),
			Impact = Imp("WispiteSwordI", SoundID.NPCHit4, 0.40f, 0.20f, 2, L(SoundID.NPCHit54, 0.26f, 0.30f))
		});
	}
}
