using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Audio;

// Moon gear and transmutations: chimes and starfall for the moon, glass for the prism, water for the tide.
public static partial class WeaponAudioTable
{
	static partial void RegisterMoon() {
		Add("MoonCrescentBlade", new WeaponSoundProfile {
			Use = Cue("CrescentU", SoundID.Item71, 0.50f, 0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.22f, 0.45f)),
			Impact = Imp("CrescentI", SoundID.Item9, 0.36f, 0.30f, 2, L(SoundID.Tink, 0.20f, 0.40f))
		}, primary: ["MoonSlashProj"]);

		Add("EclipseScythe", new WeaponSoundProfile {
			Use = Cue("EclipseU", SoundID.Item71, 0.56f, -0.25f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item103, 0.30f, -0.20f)),
			Launch = Cue("EclipseL", SoundID.Item104, 0.30f, -0.10f, 0.12f, 1, SoundLimitBehavior.IgnoreNew),
			Impact = Imp("EclipseI", SoundID.NPCHit54, 0.40f, -0.30f, 2, L(SoundID.Item9, 0.22f, -0.30f))
		}, primary: ["EclipseDiscProj"], burst: ["EclipseRiftProj"]);

		Add("MoonBow", new WeaponSoundProfile {
			Use = Cue("MoonBowU", SoundID.Item5, 0.50f, 0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.18f, 0.50f)),
			Impact = Imp("MoonBowI", SoundID.Item9, 0.34f, 0.40f, 2)
		}, burst: ["MoonRainProj"]);

		Add("HighTideBow", new WeaponSoundProfile {
			Use = Cue("TideBowU", SoundID.Item5, 0.50f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.SplashWeak, 0.30f, 0.10f)),
			Special = Cue("TideBowS", SoundID.Splash, 0.48f, -0.20f, 0.10f, 1, SoundLimitBehavior.IgnoreNew, L(SoundID.Item21, 0.26f, -0.10f)),
			Impact = Imp("TideBowI", SoundID.Item85, 0.40f, 0.10f, 2, L(SoundID.SplashWeak, 0.22f, 0.20f))
		}, burst: ["TideWaveProj"]);

		Add("MoonTome", new WeaponSoundProfile {
			Use = Cue("MoonTomeU", SoundID.Item8, 0.46f, -0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.26f, 0.20f)),
			Impact = Imp("MoonTomeI", SoundID.Item4, 0.38f, 0.20f, 1, L(SoundID.Item9, 0.24f, 0.10f))
		}, primary: ["MoonOrbProj"]);

		Add("BrokenMoonTome", new WeaponSoundProfile {
			Use = Cue("MoonFallU", SoundID.Item8, 0.46f, -0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item9, 0.30f, -0.30f)),
			Impact = Imp("MoonFallI", SoundID.Item89, 0.50f, -0.10f, 1, L(SoundID.Item27, 0.26f, -0.20f))
		}, primary: ["MoonFallProj"]);

		Add("MoonOwlStaff", new WeaponSoundProfile {
			Use = Cue("MoonOwlU", SoundID.Item44, 0.48f, 0.10f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item32, 0.30f, -0.10f)),
			Impact = Imp("MoonOwlI", SoundID.NPCHit1, 0.30f, 0.30f, 2, L(SoundID.Item9, 0.16f, 0.40f))
		}, minion: ["MoonOwlMinion"]);

		Add("GreatOwlStaff", new WeaponSoundProfile {
			Use = Cue("GreatOwlU", SoundID.Item44, 0.52f, -0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item32, 0.36f, -0.35f)),
			Impact = Imp("GreatOwlI", SoundID.NPCHit1, 0.34f, 0.00f, 2, L(SoundID.Item29, 0.18f, 0.10f))
		}, minion: ["GreatOwlMinion"]);

		Add("LunarFinchStaff", new WeaponSoundProfile {
			Use = Cue("FinchU", SoundID.Item44, 0.46f, 0.40f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item25, 0.26f, 0.50f)),
			Impact = Imp("FinchI", SoundID.Item25, 0.26f, 0.60f, 2)
		}, minion: ["LunarFinchMinion"]);

		Add("MoonTrinityStaff", new WeaponSoundProfile {
			Use = Cue("MoonTrinityU", SoundID.Item44, 0.48f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.24f, 0.30f)),
			Impact = Imp("MoonTrinityI", SoundID.Item9, 0.32f, 0.20f, 2, L(SoundID.NPCHit54, 0.16f, 0.30f))
		}, minion: ["MoonTrinityWisp"]);

		Add("MoonGauntletScepter", new WeaponSoundProfile {
			Use = Cue("MoonGauntletU", SoundID.Item44, 0.48f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item37, 0.26f, -0.10f)),
			Impact = Imp("MoonGauntletI", SoundID.Item37, 0.40f, -0.20f, 2, L(SoundID.Item9, 0.22f, -0.10f))
		}, minion: ["MoonGauntletMinion"]);

		Add("MoonSerpentTome", new WeaponSoundProfile {
			Use = Cue("MoonSerpentU", SoundID.Item8, 0.46f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item103, 0.20f, 0.20f)),
			Impact = Imp("MoonSerpentI", SoundID.NPCHit54, 0.34f, 0.10f, 2, L(SoundID.Item9, 0.18f, 0.20f))
		}, primary: ["MoonSerpentProj"]);

		Add("PrismCaster", new WeaponSoundProfile {
			Use = Cue("PrismCastU", SoundID.Item43, 0.46f, 0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.24f, 0.50f)),
			Impact = Imp("PrismCastI", SoundID.Item27, 0.40f, 0.30f, 2, L(SoundID.Tink, 0.20f, 0.50f))
		}, primary: ["PrismBurst"]);

		Add("PrismYoyo", new WeaponSoundProfile {
			Use = Cue("PrismYoyoU", SoundID.Item1, 0.40f, 0.30f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Item29, 0.18f, 0.60f)),
			Impact = Imp("PrismYoyoI", SoundID.Item27, 0.36f, 0.40f, 2)
		}, primary: ["PrismYoyoProj"]);

		Add("FloodHook", new WeaponSoundProfile {
			Use = Cue("FloodHookU", SoundID.Item1, 0.44f, -0.20f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest, L(SoundID.Splash, 0.28f, -0.10f)),
			Impact = Imp("FloodHookI", SoundID.Splash, 0.40f, -0.20f, 2, L(SoundID.NPCHit4, 0.20f, 0.10f))
		}, primary: ["FloodHookHead"]);
	}
}
