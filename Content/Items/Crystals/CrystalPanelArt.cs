using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wispbound.Content.Items.Crystals
{
	// The panel background: nine 16 px tiles from Panel.png, tiled instead of stretched to keep the 2x2 pixels square.
	public static class CrystalPanelArt
	{
		private const int T = 16;

		public static void Background(SpriteBatch sb, Rectangle r) {
			Texture2D t = CrystalSlotFx.Panel;
			Fill(sb, t, new Rectangle(T, T, T, T), new Rectangle(r.X + T, r.Y + T, r.Width - 2 * T, r.Height - 2 * T));
			Fill(sb, t, new Rectangle(T, 0, T, T), new Rectangle(r.X + T, r.Y, r.Width - 2 * T, T));
			Fill(sb, t, new Rectangle(T, 2 * T, T, T), new Rectangle(r.X + T, r.Bottom - T, r.Width - 2 * T, T));
			Fill(sb, t, new Rectangle(0, T, T, T), new Rectangle(r.X, r.Y + T, T, r.Height - 2 * T));
			Fill(sb, t, new Rectangle(2 * T, T, T, T), new Rectangle(r.Right - T, r.Y + T, T, r.Height - 2 * T));
			foreach ((int cx, int cy) in new[] { (0, 0), (2, 0), (0, 2), (2, 2) })
				sb.Draw(t, new Rectangle(cx == 0 ? r.X : r.Right - T, cy == 0 ? r.Y : r.Bottom - T, T, T), new Rectangle(cx * T, cy * T, T, T), Color.White);
		}

		private static void Fill(SpriteBatch sb, Texture2D t, Rectangle src, Rectangle dest) {
			for (int y = dest.Y; y < dest.Bottom; y += src.Height)
				for (int x = dest.X; x < dest.Right; x += src.Width) {
					int w = System.Math.Min(src.Width, dest.Right - x), h = System.Math.Min(src.Height, dest.Bottom - y);
					sb.Draw(t, new Rectangle(x, y, w, h), new Rectangle(src.X, src.Y, w, h), Color.White);
				}
		}
	}
}
