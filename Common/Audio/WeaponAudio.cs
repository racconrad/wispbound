using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using static Wispbound.Common.Audio.AudioLayers;

namespace Wispbound.Common.Audio;

public static class WeaponAudio
{
	private static SoundStyle Cast(string key, in SoundStyle primary, float pitch, params SoundStyle[] extras) =>
		Register("Wisp/Weapon/" + key, primary, 0.16f, pitch, 0.12f, 2, SoundLimitBehavior.ReplaceOldest, extras);

	private static SoundStyle Swing(string key, in SoundStyle primary, float pitch, params SoundStyle[] extras) =>
		Register("Wisp/Weapon/" + key, primary, 0.15f, pitch, 0.14f, 2, SoundLimitBehavior.ReplaceOldest, extras);

	private static SoundStyle Impact(string key, in SoundStyle primary, float pitch, params SoundStyle[] extras) =>
		Register("Wisp/Weapon/" + key, primary, 0.14f, pitch, 0.18f, 2, SoundLimitBehavior.IgnoreNew, extras);

	public static readonly SoundStyle HauntCast = Cast("HauntCast", SoundID.Item8, 0.18f,
		Layer(SoundID.AbigailAttack, 0.10f, 0.20f, 0.12f, 2),
		Layer(SoundID.Item25, 0.08f, 0.28f, 0.12f, 1));

	public static readonly SoundStyle HauntSwing = Swing("HauntSwing", SoundID.Item71, 0.25f,
		Layer(SoundID.Item1, 0.10f, 0.18f, 0.14f, 2));

	public static readonly SoundStyle HauntImpact = Impact("HauntImpact", SoundID.NPCHit54, 0.20f,
		Layer(SoundID.Item25, 0.08f, 0.35f, 0.18f, 1));

	public static readonly SoundStyle SporeCast = Cast("SporeCast", SoundID.Item106, 0.15f,
		Layer(SoundID.Grass, 0.10f, 0.10f, 0.16f, 2));

	public static readonly SoundStyle SporeSwing = Swing("SporeSwing", SoundID.Item1, -0.12f,
		Layer(SoundID.Grass, 0.10f, -0.08f, 0.16f, 2));

	public static readonly SoundStyle SporeImpact = Impact("SporeImpact", SoundID.Item17, 0.15f,
		Layer(SoundID.SplashWeak, 0.09f, 0.25f, 0.18f, 1));

	public static readonly SoundStyle ShardCast = Cast("ShardCast", SoundID.Item43, 0.25f,
		Layer(SoundID.Item29, 0.10f, 0.28f, 0.12f, 2));

	public static readonly SoundStyle ShardSwing = Swing("ShardSwing", SoundID.Item1, 0.28f,
		Layer(SoundID.Item27, 0.10f, 0.35f, 0.14f, 2));

	public static readonly SoundStyle ShardImpact = Impact("ShardImpact", SoundID.Item27, 0.22f,
		Layer(SoundID.Item30, 0.09f, 0.30f, 0.18f, 1));

	public static readonly SoundStyle StaticCast = Cast("StaticCast", SoundID.Item93, 0.15f,
		Layer(SoundID.DD2_LightningBugZap, 0.10f, 0.22f, 0.14f, 2));

	public static readonly SoundStyle StaticSwing = Swing("StaticSwing", SoundID.Item116, 0.22f,
		Layer(SoundID.DD2_LightningBugZap, 0.10f, 0.30f, 0.14f, 2));

	public static readonly SoundStyle StaticImpact = Impact("StaticImpact", SoundID.DD2_LightningBugZap, 0.12f,
		Layer(SoundID.Item125, 0.09f, 0.25f, 0.18f, 1));

	public static readonly SoundStyle VoidCast = Cast("VoidCast", SoundID.Item117, -0.22f,
		Layer(SoundID.Item103, 0.10f, -0.28f, 0.12f, 2));

	public static readonly SoundStyle VoidSwing = Swing("VoidSwing", SoundID.Item1, -0.28f,
		Layer(SoundID.Item71, 0.10f, -0.25f, 0.14f, 2));

	public static readonly SoundStyle VoidImpact = Impact("VoidImpact", SoundID.NPCHit52, -0.20f,
		Layer(SoundID.Item130, 0.09f, -0.30f, 0.18f, 1));

	public static SoundStyle? CastFor(Mark mark) => mark switch {
		Mark.Haunt => HauntCast,
		Mark.Spore => SporeCast,
		Mark.Shard => ShardCast,
		Mark.Static => StaticCast,
		Mark.Void => VoidCast,
		_ => null
	};

	public static SoundStyle? SwingFor(Mark mark) => mark switch {
		Mark.Haunt => HauntSwing,
		Mark.Spore => SporeSwing,
		Mark.Shard => ShardSwing,
		Mark.Static => StaticSwing,
		Mark.Void => VoidSwing,
		_ => null
	};

	public static SoundStyle? ImpactFor(Mark mark) => mark switch {
		Mark.Haunt => HauntImpact,
		Mark.Spore => SporeImpact,
		Mark.Shard => ShardImpact,
		Mark.Static => StaticImpact,
		Mark.Void => VoidImpact,
		_ => null
	};

	public static void Play(in SoundStyle style, Vector2 position) => AudioLayers.Play(style, position);

	public static void PlayExtras(in SoundStyle style, Vector2 position) => AudioLayers.PlayExtras(style, position);

	public static void PlayImpact(Mark mark, Vector2 position) {
		if (!Main.dedServ && ImpactFor(mark) is SoundStyle style)
			AudioLayers.Play(style, position);
	}

	public static void PlayQuietMarkUse(Item item, Vector2 position) {
		if (Main.dedServ || item.ModItem is not IMarkSource src || src.Mark == Mark.None)
			return;
		bool isSwing = item.DamageType.CountsAsClass(DamageClass.Melee)
			|| item.DamageType.CountsAsClass(DamageClass.SummonMeleeSpeed);
		if ((isSwing ? SwingFor(src.Mark) : CastFor(src.Mark)) is SoundStyle style)
			AudioLayers.Play(style, position);
	}
}
