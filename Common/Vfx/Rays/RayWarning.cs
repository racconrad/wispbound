using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wispbound.Common.Vfx.Rays;

// Where a ray is about to be, in the manner of the Empress's lances: a thin streak of its colour that brightens,
// over a faint band as wide as the part that will hurt.
internal static class RayWarning
{
	// from and to are on screen; charge runs from 0, just announced, to 1, about to fire.
	public static void Draw(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float charge) {
		float shown = Math.Clamp(charge * 5f, 0f, 1f);
		VfxArt.Line(batch, from, to, color, width * 1.4f, (0.12f + 0.2f * charge) * shown);
		VfxArt.Line(batch, from, to, color, 12f, (0.5f + 0.5f * charge) * shown);
		VfxArt.Line(batch, from, to, Color.White, 4f, (0.3f + 0.7f * charge) * shown);
	}
}
