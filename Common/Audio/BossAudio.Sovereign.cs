using Terraria.Audio;
using Terraria.ID;
using static Wispbound.Common.Audio.AudioLayers;

namespace Wispbound.Common.Audio;

public static partial class BossAudio
{
	public static readonly SoundStyle SovereignAssemble = Register(
		"Wisp/Boss/SovereignAssemble", SoundID.Item29, 0.7f, -0.25f, 0.06f, 4, SoundLimitBehavior.IgnoreNew,
		Layer(SoundID.Dig, 0.55f, -0.45f, 0.08f, 4));

	public static readonly SoundStyle SovereignSlam = Register(
		"Wisp/Boss/SovereignSlam", SoundID.Item14, 0.85f, -0.35f, 0.05f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Dig, 0.8f, -0.55f, 0.08f, 2),
		Layer(SoundID.Item70, 0.45f, -0.3f, 0.06f, 2));

	public static readonly SoundStyle SovereignSwing = Register(
		"Wisp/Boss/SovereignSwing", SoundID.Item71, 0.7f, -0.3f, 0.08f, 3, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item7, 0.4f, -0.4f, 0.08f, 3));

	public static readonly SoundStyle SovereignStab = Register(
		"Wisp/Boss/SovereignStab", SoundID.Tink, 0.85f, -0.45f, 0.05f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item14, 0.5f, -0.25f, 0.05f, 2));

	public static readonly SoundStyle SovereignShot = Register(
		"Wisp/Boss/SovereignShot", SoundID.Item72, 0.6f, 0.05f, 0.1f, 4, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item9, 0.3f, -0.2f, 0.1f, 4));

	public static readonly SoundStyle SovereignBreak = Register(
		"Wisp/Boss/SovereignBreak", SoundID.Shatter, 0.85f, -0.25f, 0.08f, 3, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item14, 0.5f, -0.3f, 0.06f, 3));

	public static readonly SoundStyle SovereignBeam = Register(
		"Wisp/Boss/SovereignBeam", SoundID.Item122, 0.75f, -0.2f, 0.05f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item72, 0.5f, -0.5f, 0.05f, 2));

	public static readonly SoundStyle SovereignIgnite = Register(
		"Wisp/Boss/SovereignIgnite", SoundID.Item119, 0.9f, -0.5f, 0.03f, 1, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item29, 0.7f, -0.6f, 0.03f, 1),
		Layer(SoundID.Roar, 0.45f, -0.2f, 0.03f, 1));
}
