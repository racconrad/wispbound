using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx;

/// <summary>A luminous wake in the game's own pixels: glowing dust left where the thing has just been.</summary>
internal static class PixelTrail
{
	public static void Emit(Vector2 center, Vector2 velocity, int dust, float spread, float scale) {
		if (Main.dedServ) return;
		for (int i = 0; i < 2; i++) {
			Vector2 at = center - velocity * (i * 0.5f) + Main.rand.NextVector2Circular(spread, spread);
			Dust spark = Dust.NewDustPerfect(at, dust, velocity * 0.08f, 0, default, scale);
			spark.noGravity = true;
		}
		Lighting.AddLight(center, 0.7f, 0.45f, 0.12f);
	}
}
