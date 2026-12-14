using Terraria.Audio;
using Terraria.ID;
using static Wispbound.Common.Audio.AudioLayers;

namespace Wispbound.Common.Audio;

public static class CreatureAudio
{
	// A miner knocking on the rock: how the Knocker is heard before it is seen.
	public static readonly SoundStyle KnockerKnock = Tune(
		SoundID.Tink, "Wisp/Creature/KnockerKnock", 0.7f, -0.6f, 0.08f, 3, SoundLimitBehavior.IgnoreNew);

	public static readonly SoundStyle KnockerWindUp = Tune(
		SoundID.NPCHit2, "Wisp/Creature/KnockerWindUp", 0.6f, -0.45f);

	public static readonly SoundStyle KnockerSlam = Register(
		"Wisp/Creature/KnockerSlam", SoundID.Item14, 0.45f, -0.3f, 0.1f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Dig, 0.8f, -0.4f));

	public static readonly SoundStyle KnockerRip = Register(
		"Wisp/Creature/KnockerRip", SoundID.Dig, 0.9f, -0.5f, 0.1f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Tink, 0.5f, -0.4f));

	public static readonly SoundStyle KnockerThrow = Tune(
		SoundID.Item1, "Wisp/Creature/KnockerThrow", 0.9f, -0.35f);

	public static readonly SoundStyle RockShatter = Register(
		"Wisp/Creature/RockShatter", SoundID.Item10, 0.8f, -0.35f, 0.15f, 3, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Dig, 0.7f, -0.2f),
		Layer(SoundID.Item45, 0.3f, 0.1f));

	public static readonly SoundStyle WandererHum = Tune(
		SoundID.Item25, "Wisp/Creature/WandererHum", 0.22f, 0.45f, 0.2f, 1, SoundLimitBehavior.IgnoreNew);

	public static readonly SoundStyle WandererCurious = Tune(
		SoundID.Item29, "Wisp/Creature/WandererCurious", 0.25f, 0.55f, 0.1f, 1, SoundLimitBehavior.IgnoreNew);

	public static readonly SoundStyle WandererStartle = Tune(
		SoundID.NPCHit5, "Wisp/Creature/WandererStartle", 0.55f, 0.6f, 0.1f, 2);

	public static readonly SoundStyle WandererBlink = Tune(
		SoundID.Item8, "Wisp/Creature/WandererBlink", 0.6f, 0.5f);

	public static readonly SoundStyle WandererVanish = Register(
		"Wisp/Creature/WandererVanish", SoundID.Item8, 0.55f, 0.15f, 0.08f, 2, SoundLimitBehavior.ReplaceOldest,
		Layer(SoundID.Item25, 0.35f, 0.3f));
}
