using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Warning shapes in world coordinates, for use inside NPC and projectile draw hooks.</summary>
internal static class Telegraph
{
	public static void Line(Vector2 from, Vector2 to, Color color, float width = 2f) {
		if (width <= 4f) WarnLine.Draw(Main.spriteBatch, from - Main.screenPosition, to - Main.screenPosition, color, 0.85f);
		else VfxArt.Beam(Main.spriteBatch, from - Main.screenPosition, to - Main.screenPosition, color, width, 1f);
	}

	public static void Box(Rectangle area, Color color) =>
		Line(new Vector2(area.Left, area.Center.Y), new Vector2(area.Right, area.Center.Y), color, area.Height);
}
