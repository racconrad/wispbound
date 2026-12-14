using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;
using static Wispbound.Common.Audio.AudioLayers;

namespace Wispbound.Common.Audio;

public static partial class BossAudio
{
	private const string ElderChimeAsset = "Wispbound/Assets/Sounds/Bosses/ElderWispChime";
	private static readonly SoundStyle ElderChimeMod = new(ElderChimeAsset);

	public static void Play(in SoundStyle style, Vector2 position) => AudioLayers.Play(style, position);

	public static readonly SoundStyle ElderWispIntro = Register(
		"Wisp/Boss/ElderWispIntro", SoundID.ScaryScream, 0.58f, 0f, 0.06f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item25, 0.55f, -0.18f, 0.06f, 1),
		Layer(ElderChimeMod, 0.24f, -0.10f, 0.05f, 1));

	public static readonly SoundStyle ElderWispCreak = Register(
		"Wisp/Boss/ElderWispCreak", SoundID.NPCHit11, 0.55f, 0f, 0.14f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Dig, 0.60f, -0.45f, 0.12f, 2),
		Layer(SoundID.Grass, 0.30f, -0.35f, 0.15f, 2));

	public static readonly SoundStyle ElderWispLantern = Register(
		"Wisp/Boss/ElderWispLantern", SoundID.Item161, 0.60f, -0.10f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item24, 0.50f, -0.15f, 0.10f, 2),
		Layer(SoundID.Item29, 0.38f, -0.25f, 0.08f, 2));

	public static readonly SoundStyle ElderWispChime = Register(
		"Wisp/Boss/ElderWispChime", SoundID.Pixie, 0.58f, 0.15f, 0.12f, 3, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item25, 0.48f, 0.25f, 0.10f, 3),
		Layer(ElderChimeMod, 0.28f, 0f, 0.10f, 3));

	public static readonly SoundStyle ElderWispDeath = Tune(
		SoundID.NPCDeath52, "Wisp/Boss/ElderWispDeath", 0.85f, -0.18f, 0.05f, 1);

	public static readonly SoundStyle HollowSovereignIntro = Register(
		"Wisp/Boss/HollowSovereignIntro", SoundID.MoonLord, 0.72f, 0f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item130, 0.62f, -0.35f, 0.05f, 1),
		Layer(SoundID.Item117, 0.45f, -0.40f, 0.05f, 1));

	public static readonly SoundStyle HollowSovereignGravity = Register(
		"Wisp/Boss/HollowSovereignGravity", SoundID.Item115, 0.68f, -0.05f, 0.08f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item117, 0.52f, -0.40f, 0.08f, 2));

	public static readonly SoundStyle HollowSovereignOrb = Register(
		"Wisp/Boss/HollowSovereignOrb", SoundID.Item117, 0.65f, -0.18f, 0.12f, 3, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item103, 0.45f, -0.25f, 0.12f, 3));

	public static readonly SoundStyle HollowSovereignCage = Register(
		"Wisp/Boss/HollowSovereignCage", SoundID.Item130, 0.65f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item27, 0.55f, -0.12f, 0.08f, 2),
		Layer(SoundID.Tink, 0.40f, -0.35f, 0.08f, 2));

	public static readonly SoundStyle HollowSovereignCollapse = Register(
		"Wisp/Boss/HollowSovereignCollapse", SoundID.Item114, 0.78f, -0.35f, 0.06f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item14, 0.55f, -0.45f, 0.06f, 1),
		Layer(SoundID.DD2_EtherianPortalOpen, 0.45f, -0.25f, 0.05f, 1));

	public static readonly SoundStyle HollowSovereignMirror = Register(
		"Wisp/Boss/HollowSovereignMirror", SoundID.Item71, 0.68f, 0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.DD2_GhastlyGlaivePierce, 0.48f, -0.15f, 0.10f, 2));

	public static readonly SoundStyle HollowSovereignDeath = Tune(
		SoundID.NPCDeath62, "Wisp/Boss/HollowSovereignDeath", 0.85f, -0.20f, 0.05f, 1);

	public static readonly SoundStyle AlkonostIntro = Register(
		"Wisp/Boss/AlkonostIntro", SoundID.Item161, 0.72f, 0f, 0.04f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item25, 0.55f, 0.25f, 0.04f, 1),
		Layer(SoundID.Item26, 0.45f, 0.30f, 0.03f, 1));

	public static readonly SoundStyle AlkonostChoirNote = Register(
		"Wisp/Boss/AlkonostChoirNote", SoundID.Item26, 0.65f, 0f, 0.04f, 4, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item162, 0.40f, 0.15f, 0.05f, 4));

	public static readonly SoundStyle AlkonostChorus = Register(
		"Wisp/Boss/AlkonostChorus", SoundID.Item164, 0.70f, 0.15f, 0.05f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item29, 0.50f, 0.20f, 0.05f, 2),
		Layer(SoundID.Item26, 0.42f, 0.45f, 0.04f, 2));

	public static readonly SoundStyle AlkonostGlissando = Register(
		"Wisp/Boss/AlkonostGlissando", SoundID.Item165, 0.66f, 0f, 0.06f, 3, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item105, 0.42f, 0.15f, 0.06f, 3));

	public static readonly SoundStyle AlkonostDeath = Tune(
		SoundID.NPCDeath65, "Wisp/Boss/AlkonostDeath", 0.85f, 0.15f, 0.04f, 1);

	public static readonly SoundStyle SirinIntro = Register(
		"Wisp/Boss/SirinIntro", SoundID.AbigailCry, 0.72f, 0f, 0.04f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item35, 0.60f, -0.45f, 0.04f, 1),
		Layer(SoundID.Item163, 0.45f, -0.30f, 0.04f, 1));

	public static readonly SoundStyle SirinSong = Register(
		"Wisp/Boss/SirinSong", SoundID.Item163, 0.66f, -0.15f, 0.06f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.AbigailAttack, 0.50f, -0.20f, 0.06f, 2));

	public static readonly SoundStyle SirinBell = Register(
		"Wisp/Boss/SirinBell", SoundID.Item35, 0.76f, -0.05f, 0.05f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item166, 0.50f, -0.35f, 0.04f, 2),
		Layer(SoundID.Tink, 0.36f, -0.65f, 0.05f, 2));

	public static readonly SoundStyle SirinDeath = Tune(
		SoundID.NPCDeath65, "Wisp/Boss/SirinDeath", 0.85f, -0.28f, 0.04f, 1);

	// Shared cues. Each is its own layered stack, so no two of them are the same vanilla sound with a different pitch.
	public static readonly SoundStyle WarnTick = Register(
		"Wisp/Cue/WarnTick", SoundID.Item35, 0.34f, 0.6f, 0.04f, 3, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.MenuTick, 0.30f, 0.4f, 0.04f, 3));

	public static readonly SoundStyle FeatherSwish = Register(
		"Wisp/Cue/FeatherSwish", SoundID.Item9, 0.40f, 0.5f, 0.10f, 3, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item7, 0.30f, 0.3f, 0.10f, 3));

	public static readonly SoundStyle LanternSwing = Register(
		"Wisp/Cue/LanternSwing", SoundID.Item7, 0.55f, -0.45f, 0.06f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item24, 0.30f, -0.6f, 0.06f, 2));

	public static readonly SoundStyle LanternSlam = Register(
		"Wisp/Cue/LanternSlam", SoundID.Item14, 0.62f, -0.5f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Tink, 0.55f, -0.7f, 0.05f, 1),
		Layer(SoundID.Item161, 0.35f, -0.4f, 0.05f, 1));

	public static readonly SoundStyle FaeCast = Register(
		"Wisp/Cue/FaeCast", SoundID.Pixie, 0.50f, 0.3f, 0.12f, 3, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item4, 0.30f, 0.5f, 0.10f, 3));
}
