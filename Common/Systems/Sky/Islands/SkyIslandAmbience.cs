using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Sky.Islands;

// What makes an island feel alive around the local player: passing cloud, motes of its own colour and far birds.
public class SkyIslandAmbience : ModSystem
{
	private const float Reach = 1600f;

	public override void PostUpdateEverything() {
		if (Main.dedServ || Main.gameMenu || !Effects.Ambient) return;
		Vector2 player = Main.LocalPlayer.Center;
		foreach ((Point tile, IslandTheme theme) in SkyIslandRegistry.Islands) {
			Vector2 center = tile.ToVector2() * 16f;
			if (Vector2.DistanceSquared(center, player) > Reach * Reach) continue;
			Live(center, theme);
			return;
		}
	}

	private static void Live(Vector2 center, IslandTheme theme) {
		float wind = Main.windSpeedCurrent >= 0f ? 1f : -1f;
		uint tick = Main.GameUpdateCount;
		if (tick % 24 == 0)
			new SmokeParticle(center + new Vector2(Main.rand.NextFloat(-700f, 700f), Main.rand.NextFloat(80f, 320f)),
				new Vector2(wind * Main.rand.NextFloat(0.4f, 1f), 0f), Color.White * 0.7f, 1.4f, 2.6f, 120, 1f, 0f).Emit();
		if (tick % 9 == 0)
			new RoundGlowParticle(center + new Vector2(Main.rand.NextFloat(-560f, 560f), Main.rand.NextFloat(-380f, 80f)),
				new Vector2(wind * 0.15f, -Main.rand.NextFloat(0.15f, 0.5f)), Mote(theme), Main.rand.NextFloat(0.35f, 0.65f), 110, 1f).Emit();
		if (tick % 420 == 0) {
			Vector2 start = center + new Vector2(-wind * 620f, -Main.rand.NextFloat(260f, 440f));
			for (int i = 0; i < 4; i++)
				new BirdParticle(start + new Vector2(-wind * i * 26f, i % 2 * 18f + i * 4f), new Vector2(wind * 3.2f, -0.2f), i * 7).Emit(700f);
		}
	}

	private static Color Mote(IslandTheme theme) => theme switch {
		IslandTheme.Sun => new Color(255, 205, 90),
		IslandTheme.Moon or IslandTheme.Pond => new Color(150, 200, 255),
		IslandTheme.Nest => new Color(255, 150, 200),
		IslandTheme.Bell => new Color(255, 232, 170),
		// The shrine holds the evil the world lacks.
		IslandTheme.Rot => WorldGen.crimson ? new Color(175, 105, 255) : new Color(255, 75, 70),
		_ => new Color(220, 235, 255),
	};
}
