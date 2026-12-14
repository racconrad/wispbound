using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;

namespace Wispbound.Common.Audio;

public static class AudioLayers
{
	private readonly record struct LayeredCue(float BasePitch, float BaseVolume, SoundStyle[] Extras);

	private static readonly Dictionary<string, LayeredCue> Cues = new();

	public static SoundStyle Tune(in SoundStyle baseStyle, string id, float volume, float pitch = 0f,
		float pitchVar = 0.10f, int max = 2, SoundLimitBehavior limit = SoundLimitBehavior.ReplaceOldest) =>
		baseStyle with {
			Identifier = id,
			Volume = volume,
			Pitch = pitch,
			PitchVariance = pitchVar,
			MaxInstances = max,
			SoundLimitBehavior = limit
		};

	public static SoundStyle Layer(in SoundStyle baseStyle, float volume, float pitch = 0f,
		float pitchVar = 0.10f, int max = 2, SoundLimitBehavior limit = SoundLimitBehavior.IgnoreNew) =>
		baseStyle with {
			Volume = volume,
			Pitch = pitch,
			PitchVariance = pitchVar,
			MaxInstances = max,
			SoundLimitBehavior = limit
		};

	public static SoundStyle Register(string id, in SoundStyle primary, float volume, float pitch = 0f,
		float pitchVar = 0.10f, int max = 2, SoundLimitBehavior limit = SoundLimitBehavior.ReplaceOldest,
		params SoundStyle[] extras) {
		for (int i = 0; i < extras.Length; i++) {
			if (string.IsNullOrEmpty(extras[i].Identifier))
				extras[i] = extras[i] with { Identifier = $"{id}#{i + 2}" };
		}
		Cues[id] = new LayeredCue(pitch, volume, extras);
		return Tune(primary, id, volume, pitch, pitchVar, max, limit);
	}

	public static void Play(in SoundStyle primary, Vector2 position) {
		if (Main.dedServ)
			return;
		SoundEngine.PlaySound(primary, position);
		PlayExtras(primary, position);
	}

	public static void PlayExtras(in SoundStyle primary, Vector2 position) {
		if (Main.dedServ || string.IsNullOrEmpty(primary.Identifier))
			return;
		if (!Cues.TryGetValue(primary.Identifier, out LayeredCue cue))
			return;

		float deltaPitch = primary.Pitch - cue.BasePitch;
		float volScale = cue.BaseVolume > 0f ? primary.Volume / cue.BaseVolume : 1f;
		foreach (SoundStyle extra in cue.Extras) {
			SoundStyle adjusted = extra with {
				Pitch = MathHelper.Clamp(extra.Pitch + deltaPitch, -1f, 1f),
				Volume = MathHelper.Clamp(extra.Volume * volScale, 0f, 1f)
			};
			SoundEngine.PlaySound(adjusted, position);
		}
	}
}
