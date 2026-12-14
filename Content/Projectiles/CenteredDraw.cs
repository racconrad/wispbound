using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Content.Projectiles
{
	// The sheet sprites are larger than their hitboxes, so they are drawn around the center instead of the default offset.
	internal static class CenteredDraw
	{
		public static bool Sprite(Projectile projectile, SpriteEffects effects = SpriteEffects.None) {
			Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
			Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type], 0, projectile.frame);
			Main.EntitySpriteDraw(texture, projectile.Center - Main.screenPosition, frame, Color.White * projectile.Opacity,
				projectile.rotation, frame.Size() * 0.5f, projectile.scale, effects);
			return false;
		}
	}
}
