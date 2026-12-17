using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

// Lost relics, marble legends, keeper and prism drops, and the guardians' special weapons.
public static partial class WeaponAudioTable
{
	static partial void RegisterRelics() {
		// The Enchanted relics ring like the Enchanted Sword; the True ones add the hallowed chime.
		Add("EnchantedBow", new WeaponSoundProfile {
			Use = Cue("EnchBowU", SoundID.Item5, 0.48f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item9, 0.20f, 0.40f)),
			Impact = Imp("EnchBowI", SoundID.Item10, 0.34f, 0.30f, 2)
		}, primary: ["LightArrowProj"]);

		Add("EnchantedStaff", new WeaponSoundProfile {
			Use = Cue("EnchStaffU", SoundID.Item43, 0.46f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item9, 0.20f, 0.30f)),
			Impact = Imp("EnchStaffI", SoundID.Item10, 0.36f, 0.10f, 2, L(SoundID.Tink, 0.16f, 0.40f))
		}, primary: ["LightLanceProj"]);

		Add("EnchantedLash", new WeaponSoundProfile {
			Use = Cue("EnchLashU", SoundID.Item152, 0.48f, 0.20f, 0.08f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item9, 0.20f, 0.40f)),
			Impact = Imp("EnchLashI", SoundID.Item153, 0.40f, 0.30f, 1)
		}, primary: ["EnchantedWhip"]);

		Add("TrueBlade", new WeaponSoundProfile {
			Use = Cue("TrueBladeU", SoundID.Item1, 0.50f, 0.00f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item60, 0.26f, 0.10f)),
			Impact = Imp("TrueBladeI", SoundID.Item10, 0.40f, -0.10f, 2, L(SoundID.Item29, 0.18f, 0.20f))
		}, primary: ["LightCrescentProj"]);

		Add("TrueBow", new WeaponSoundProfile {
			Use = Cue("TrueBowU", SoundID.Item5, 0.50f, 0.00f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item60, 0.20f, 0.30f)),
			Impact = Imp("TrueBowI", SoundID.Item10, 0.36f, 0.10f, 2, L(SoundID.Item29, 0.14f, 0.40f))
		});

		Add("TrueStaff", new WeaponSoundProfile {
			Use = Cue("TrueStaffU", SoundID.Item43, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item60, 0.24f, 0.00f)),
			Impact = Imp("TrueStaffI", SoundID.Item27, 0.38f, 0.10f, 2, L(SoundID.Item29, 0.18f, 0.30f))
		}, minion: ["GuardianCrystalProj"]);

		// The marble legends: stone, gold thread and the guardian's bronze.
		Add("AthenaVeil", new WeaponSoundProfile {
			Use = Cue("AthenaU", SoundID.Item8, 0.40f, 0.40f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.16f, 0.60f)),
			Impact = Imp("AthenaI", SoundID.Tink, 0.30f, 0.50f, 2)
		}, primary: ["AthenaThread"], burst: ["AthenaSnake"]);

		Add("MarbleLament", new WeaponSoundProfile {
			Use = Cue("LamentU", SoundID.Item43, 0.46f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.20f, -0.10f)),
			Impact = Imp("LamentI", SoundID.Dig, 0.40f, 0.20f, 2, L(SoundID.Tink, 0.20f, 0.00f))
		}, primary: ["LamentShard"]);

		Add("GuardianSpear", new WeaponSoundProfile {
			Use = Cue("GSpearU", SoundID.Item1, 0.50f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item7, 0.30f, -0.10f)),
			Impact = Imp("GSpearI", SoundID.NPCHit4, 0.40f, -0.10f, 2, L(SoundID.Tink, 0.20f, -0.20f))
		}, primary: ["GuardianSpearThrown"]);

		// Keeper drops: paper and seals for the Librarian, iron and the bell for the Custodian.
		Add("ArchiveTome", new WeaponSoundProfile {
			Use = Cue("ArchiveU", SoundID.Item8, 0.44f, 0.00f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item32, 0.24f, 0.30f)),
			Impact = Imp("ArchiveI", SoundID.Item10, 0.32f, -0.20f, 2, L(SoundID.Item32, 0.18f, 0.50f))
		}, primary: ["SeekerBolt"]);

		Add("ShackleBlade", new WeaponSoundProfile {
			Use = Cue("ShackleU", SoundID.Item1, 0.50f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item52, 0.26f, -0.10f)),
			Impact = Imp("ShackleI", SoundID.NPCHit4, 0.40f, -0.30f, 2, L(SoundID.Unlock, 0.22f, -0.20f))
		});

		Add("TollTome", new WeaponSoundProfile {
			Use = Cue("TollU", SoundID.Item35, 0.54f, -0.40f, 0.06f, 1, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.20f, -0.30f)),
			Impact = Imp("TollI", SoundID.Tink, 0.32f, -0.30f, 2)
		}, primary: ["TollRing"]);

		Add("WardenStaff", new WeaponSoundProfile {
			Use = Cue("WardenU", SoundID.Item44, 0.48f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item52, 0.26f, -0.20f)),
			Impact = Imp("WardenI", SoundID.NPCHit4, 0.36f, -0.20f, 2)
		}, minion: ["WardenMinion"]);

		// Prism drops: sap, spores and sprouts.
		Add("SapBlade", new WeaponSoundProfile {
			Use = Cue("SapU", SoundID.Item1, 0.48f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.26f, 0.00f)),
			Impact = Imp("SapI", SoundID.NPCHit3, 0.36f, 0.10f, 2, L(SoundID.SplashWeak, 0.20f, 0.20f)),
			Special = Cue("SapS", SoundID.NPCDeath1, 0.40f, 0.10f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item17, 0.24f, 0.00f))
		}, burst: ["AreaBlast"]);

		Add("SporeTome", new WeaponSoundProfile {
			Use = Cue("SporeTomeU", SoundID.Item106, 0.44f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.24f, -0.10f)),
			Special = Cue("SporeTomeS", SoundID.NPCDeath1, 0.42f, -0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item54, 0.26f, -0.10f)),
			Impact = Imp("SporeTomeI", SoundID.Item17, 0.30f, 0.10f, 2),
			KillSpecial = true
		}, primary: ["SporeLantern"]);

		Add("SproutStaff", new WeaponSoundProfile {
			Use = Cue("SproutU", SoundID.Item44, 0.46f, 0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Grass, 0.30f, 0.20f)),
			Impact = Imp("SproutI", SoundID.Grass, 0.36f, 0.20f, 2, L(SoundID.Item17, 0.18f, 0.30f))
		}, minion: ["SproutMinion"]);

		// The guardians' special weapons.
		Add("CrystalGrimoire", new WeaponSoundProfile {
			Use = Cue("GrimoireU", SoundID.Item29, 0.40f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item43, 0.24f, 0.10f)),
			Impact = Imp("GrimoireI", SoundID.Item27, 0.38f, 0.20f, 2, L(SoundID.Tink, 0.20f, 0.40f))
		}, primary: ["GrimoireFocus"]);

		Add("RiftKey", new WeaponSoundProfile {
			Use = Cue("RiftKeyU", SoundID.Item1, 0.48f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Unlock, 0.30f, 0.10f)),
			Launch = Cue("RiftKeyL", SoundID.Item104, 0.30f, 0.10f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("RiftKeyI", SoundID.NPCHit54, 0.36f, -0.10f, 2, L(SoundID.Item103, 0.18f, 0.00f))
		}, primary: ["RiftSlash"]);

		Add("SentryLanternStaff", new WeaponSoundProfile {
			Use = Cue("SentryLanternU", SoundID.Item44, 0.46f, 0.00f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item20, 0.28f, -0.10f)),
			Impact = Imp("SentryLanternI", SoundID.Item45, 0.32f, 0.20f, 2)
		}, minion: ["LanternSentry"]);

		Add("StormJavelin", new WeaponSoundProfile {
			Use = Cue("JavelinU", SoundID.Item1, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item7, 0.30f, 0.10f)),
			Impact = Imp("JavelinI", SoundID.Item93, 0.44f, -0.10f, 2, L(SoundID.DD2_LightningBugZap, 0.26f, 0.00f))
		}, primary: ["JavelinProj"]);

		Add("TrinityStaff", new WeaponSoundProfile {
			Use = Cue("TrinityU", SoundID.Item44, 0.46f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.22f, 0.30f)),
			Impact = Imp("TrinityI", SoundID.NPCHit54, 0.30f, 0.30f, 2)
		}, minion: ["TrinityWisp"]);
	}
}
