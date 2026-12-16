using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx;

// Fading copies of a projectile's own sprite where it just was.
internal static class SpriteGhosts
{
	public static void Draw(Projectile p, in VfxTrail trail, Color light) {
		Texture2D texture = TextureAssets.Projectile[p.type].Value;
		int frames = System.Math.Max(1, Main.projFrames[p.type]);
		// A sheet whose frames were never declared would be copied whole: its shape gives it away.
		if (frames == 1 && (texture.Height > texture.Width * 1.6f || texture.Width > texture.Height * 1.6f)) return;
		Rectangle frame = texture.Frame(1, frames, 0, p.frame % frames);
		SpriteEffects flip = p.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		int count = System.Math.Min(trail.Count, 7);
		for (int i = count - 1; i >= 1; i--) {
			float fade = (1f - i / (float)count) * 0.6f * p.Opacity;
			Color color = Color.Lerp(light, Color.White, 0.3f) with { A = 40 } * fade;
			Main.EntitySpriteDraw(texture, trail.Sample(i) - Main.screenPosition, frame, color, p.rotation,
				frame.Size() * 0.5f, p.scale, flip);
		}
	}
}
