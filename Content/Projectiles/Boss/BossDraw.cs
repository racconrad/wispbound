using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Boss
{
	internal static class BossDraw
	{
		public static void Line(Vector2 from, Vector2 to, Color color, float width) {
			if (width <= 4f) WarnLine.Draw(Main.spriteBatch, from - Main.screenPosition, to - Main.screenPosition, color, 0.85f);
			else VfxArt.Beam(Main.spriteBatch, from - Main.screenPosition, to - Main.screenPosition, color, width, 1f);
		}

		public static void Sprite(Texture2D texture, Vector2 world, Color color, float rotation = 0f) {
			Main.EntitySpriteDraw(texture, world - Main.screenPosition, null, color, rotation,
				texture.Size() * 0.5f, 1f, SpriteEffects.None);
		}

		// Top of the first standable tile below a point; player feet height if there is none.
		public static float GroundY(Vector2 from) {
			int x = (int)(from.X / 16f);
			int start = (int)(from.Y / 16f);
			for (int y = start; y < start + 30; y++) {
				Tile tile = Framing.GetTileSafely(x, y);
				if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType])) {
					return y * 16f;
				}
			}
			return from.Y + 21f;
		}
	}
}
