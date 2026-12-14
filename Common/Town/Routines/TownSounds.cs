using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Town.Routines;

/// <summary>What a busy townsperson sounds like, in the game's own sounds, quiet and only where they are.</summary>
internal static class TownSounds
{
	private static readonly Dictionary<int, (SoundStyle Sound, int Every)> Each = new() {
		[Activities.Read] = (SoundID.Grab with { Volume = 0.25f, Pitch = 0.5f }, 170),
		[Activities.Eat] = (SoundID.Item2 with { Volume = 0.35f }, 120),
		[Activities.Drink] = (SoundID.Item3 with { Volume = 0.35f }, 150),
		[Activities.Warm] = (SoundID.Item34 with { Volume = 0.12f, Pitch = -0.4f }, 90),
		[Activities.Cook] = (SoundID.Item34 with { Volume = 0.1f, Pitch = 0.2f }, 75),
		[Activities.Craft] = (SoundID.Item37 with { Volume = 0.3f, PitchVariance = 0.2f }, 50),
		[Activities.Garden] = (SoundID.Splash with { Volume = 0.25f, Pitch = 0.4f }, 110),
		[Activities.Play] = (SoundID.Item26 with { Volume = 0.45f, PitchVariance = 0.6f }, 24),
		[Activities.Sleep] = (SoundID.Item24 with { Volume = 0.2f, Pitch = -0.8f }, 150),
		[Activities.Stargaze] = (SoundID.Item29 with { Volume = 0.12f, Pitch = 0.6f }, 300),
		[Activities.Fish] = (SoundID.SplashWeak with { Volume = 0.3f }, 200),
		[Activities.Hum] = (SoundID.Item26 with { Volume = 0.2f, Pitch = 0.3f, PitchVariance = 0.4f }, 45),
	};

	public static void Play(NPC npc, int activity) {
		// Offset by who they are, so two of them never sound as one.
		if (Each.TryGetValue(activity, out var entry) && (Main.GameUpdateCount + (ulong)npc.whoAmI * 37) % (ulong)entry.Every == 0)
			SoundEngine.PlaySound(entry.Sound, npc.Center);
	}
}
