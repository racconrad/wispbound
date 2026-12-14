using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	internal static class EnemyBeamDraw
	{
		public static void Line(SpriteBatch sb, Vector2 start, Vector2 end, Color color, float width) {
			if (width <= 4f) WarnLine.Draw(sb, start - Main.screenPosition, end - Main.screenPosition, color, 0.85f);
			else VfxArt.Beam(sb, start - Main.screenPosition, end - Main.screenPosition, color, width, 1f);
		}

		public static void Ray(SpriteBatch sb, Vector2 start, Vector2 end, Color color, float width,
            RayStyle style = RayStyle.Neutral, float strength = 1f) =>
            RayVfx.Draw(sb, start - Main.screenPosition, end - Main.screenPosition, color, width, strength, style);
	}
}
