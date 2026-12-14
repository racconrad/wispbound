using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Content.Projectiles.Abyss;

public partial class GauntletMinion
{
	private static readonly Color Shade = new(52, 26, 100);

	// The colour of its trail and rim, matching the light in the cuff.
	protected virtual Color Glow => new(24, 224, 248);

	// Shadows far behind, a lit trail close behind, a thin rim of light; the gauntlet itself draws on top.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D sheet = TextureAssets.Projectile[Type].Value;
		Rectangle frame = sheet.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
		Vector2 origin = frame.Size() * 0.5f;
		Vector2 offset = Projectile.Size * 0.5f - Main.screenPosition;

		void Copy(Vector2 at, Color color, float rotation, int direction) => Main.EntitySpriteDraw(sheet, at, frame, color,
			rotation, origin, 1f, direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);

		int length = Projectile.oldPos.Length;
		for (int i = length - 1; i > 0; i--) {
			if (Projectile.oldPos[i] == Vector2.Zero)
				continue;
			float fade = 1f - i / (float)length;
			Color color = i > length / 2 ? Shade * (fade + 0.3f) : (Glow with { A = 0 }) * (fade * 0.55f);
			Copy(Projectile.oldPos[i] + offset, color, Projectile.oldRot[i], Projectile.oldSpriteDirection[i]);
		}
		for (int i = 0; i < 4; i++)
			Copy(Projectile.position + offset + (i * MathHelper.PiOver2).ToRotationVector2() * 2f,
				(Glow with { A = 0 }) * 0.3f, Projectile.rotation, Projectile.spriteDirection);
		return true;
	}
}
