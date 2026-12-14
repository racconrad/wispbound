using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// The path a blade tip has just covered: three thin arcs, brightest at the blade.
internal static class SwingSmear
{
	// turn is the direction the blade is rotating, swept how many radians of the path to show.
	public static void Draw(Vector2 center, float rotation, int turn, float swept, float radius, Color edge, Color body,
		float strength) {
		for (int ring = 0; ring < 3; ring++) {
			Color color = ring == 0 ? edge : body;
			float r = radius - ring * 5f;
			Vector2 from = center + rotation.ToRotationVector2() * r;
			for (int i = 1; i <= 10; i++) {
				Vector2 to = center + (rotation - turn * swept * i / 10f).ToRotationVector2() * r;
				PixelShapes.Line(Main.spriteBatch, from, to, color * ((1f - i / 11f) * (1f - ring * 0.2f) * strength));
				from = to;
			}
		}
	}
}
