using Terraria.Audio;
using Terraria.ID;
using static Wispbound.Common.Audio.AudioLayers;

namespace Wispbound.Common.Audio;

public static partial class BossAudio
{
	public static readonly SoundStyle HuntMasterIntro = Register(
		"Wisp/Boss/HuntMasterIntro", SoundID.Item119, 0.78f, -0.20f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.DD2_WyvernScream, 0.55f, -0.25f, 0.05f, 1),
		Layer(SoundID.Zombie53, 0.45f, -0.10f, 0.05f, 1));

	public static readonly SoundStyle HuntMasterHornLow = Register(
		"Wisp/Boss/HuntMasterHornLow", SoundID.DD2_WyvernScream, 0.75f, -0.42f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item119, 0.52f, -0.35f, 0.08f, 2));

	public static readonly SoundStyle HuntMasterHornHigh = Register(
		"Wisp/Boss/HuntMasterHornHigh", SoundID.DD2_WyvernScream, 0.72f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item160, 0.45f, 0.10f, 0.08f, 2));

	public static readonly SoundStyle HuntMasterPack = Register(
		"Wisp/Boss/HuntMasterPack", SoundID.Zombie53, 0.80f, 0.05f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.DeerclopsScream, 0.42f, 0.25f, 0.08f, 2));

	public static readonly SoundStyle HuntMasterDeath = Tune(
		SoundID.DD2_BetsyDeath, "Wisp/Boss/HuntMasterDeath", 0.85f, -0.20f, 0.05f, 1);

	public static readonly SoundStyle PoludnitsaIntro = Register(
		"Wisp/Boss/PoludnitsaIntro", SoundID.Item163, 0.72f, 0.25f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item71, 0.55f, 0.30f, 0.05f, 1),
		Layer(SoundID.Pixie, 0.38f, 0.35f, 0.06f, 1));

	public static readonly SoundStyle PoludnitsaShimmer = Register(
		"Wisp/Boss/PoludnitsaShimmer", SoundID.Shimmer1, 0.62f, 0.20f, 0.12f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Pixie, 0.42f, 0.20f, 0.12f, 2));

	public static readonly SoundStyle PoludnitsaSickle = Register(
		"Wisp/Boss/PoludnitsaSickle", SoundID.Item71, 0.72f, 0.28f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item116, 0.45f, 0.20f, 0.12f, 2));

	public static readonly SoundStyle PoludnitsaFlare = Register(
		"Wisp/Boss/PoludnitsaFlare", SoundID.Item73, 0.64f, 0.22f, 0.12f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item34, 0.42f, 0.35f, 0.12f, 2));

	public static readonly SoundStyle PoludnitsaRiddle = Register(
		"Wisp/Boss/PoludnitsaRiddle", SoundID.Item166, 0.75f, 0.15f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item29, 0.50f, 0.30f, 0.05f, 1));

	public static readonly SoundStyle PoludnitsaDeath = Tune(
		SoundID.NPCDeath7, "Wisp/Boss/PoludnitsaDeath", 0.85f, -0.25f, 0.05f, 1);

	public static readonly SoundStyle RaijuIntro = Register(
		"Wisp/Boss/RaijuIntro", SoundID.DeerclopsScream, 0.75f, 0.22f, 0.06f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Thunder, 0.65f, 0.15f, 0.08f, 1),
		Layer(SoundID.DD2_LightningBugZap, 0.45f, 0.10f, 0.08f, 1));

	public static readonly SoundStyle RaijuSnap = Register(
		"Wisp/Boss/RaijuSnap", SoundID.DD2_LightningBugZap, 0.58f, 0f, 0.16f, 3, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item93, 0.38f, 0.15f, 0.16f, 3));

	public static readonly SoundStyle RaijuGrowl = Register(
		"Wisp/Boss/RaijuGrowl", SoundID.DeerclopsScream, 0.68f, -0.12f, 0.10f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Zombie53, 0.52f, -0.25f, 0.10f, 2),
		Layer(SoundID.DD2_LightningAuraZap, 0.35f, -0.15f, 0.10f, 2));

	public static readonly SoundStyle RaijuDischarge = Register(
		"Wisp/Boss/RaijuDischarge", SoundID.Thunder, 0.74f, 0f, 0.10f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item92, 0.54f, 0.15f, 0.12f, 2),
		Layer(SoundID.DD2_LightningAuraZap, 0.42f, 0.10f, 0.12f, 2));

	public static readonly SoundStyle RaijuDeath = Tune(
		SoundID.DeerclopsDeath, "Wisp/Boss/RaijuDeath", 0.85f, 0.28f, 0.05f, 1);

	public static readonly SoundStyle ReedBailiffIntro = Register(
		"Wisp/Boss/ReedBailiffIntro", SoundID.Zombie20, 0.74f, -0.22f, 0.05f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.DeerclopsRubbleAttack, 0.65f, -0.18f, 0.05f, 1),
		Layer(SoundID.Splash, 0.55f, -0.20f, 0.06f, 1));

	public static readonly SoundStyle ReedBailiffSplash = Register(
		"Wisp/Boss/ReedBailiffSplash", SoundID.Splash, 0.72f, -0.15f, 0.12f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item84, 0.40f, -0.30f, 0.12f, 2));

	public static readonly SoundStyle ReedBailiffTide = Register(
		"Wisp/Boss/ReedBailiffTide", SoundID.Item84, 0.70f, -0.05f, 0.10f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.SplashWeak, 0.58f, -0.25f, 0.10f, 2),
		Layer(SoundID.WormDig, 0.35f, -0.35f, 0.08f, 2));

	public static readonly SoundStyle ReedBailiffMillstone = Register(
		"Wisp/Boss/ReedBailiffMillstone", SoundID.DeerclopsRubbleAttack, 0.74f, 0f, 0.10f, 2, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Item69, 0.62f, -0.20f, 0.10f, 2),
		Layer(SoundID.Dig, 0.45f, -0.35f, 0.10f, 2));

	public static readonly SoundStyle ReedBailiffDeath = Tune(
		SoundID.NPCDeath19, "Wisp/Boss/ReedBailiffDeath", 0.85f, -0.18f, 0.05f, 1);
}
