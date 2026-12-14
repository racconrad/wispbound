using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Content.Projectiles.Boss
{
	public partial class ElderHand
	{
		private const float HandScale = 1f;

		// Pivots in the 96x96 frame: the top of the hanging sleeve, the wrist of the sideways poses, the middle of the fist.
		private static readonly Vector2 HangPivot = new(44f, 12f), WristPivot = new(14f, 46f), FistPivot = new(46f, 44f);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			Rectangle frame = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
			Player player = Main.player[Main.npc[(int)Projectile.ai[0]].target];
			bool faceRight = player.Center.X >= Projectile.Center.X;
			Vector2 origin;
			float rotation;
			SpriteEffects effects;
			if (pose == Rest) {
				// hangs from the shoulder, fingers curled toward the player; both hands agree
				origin = HangPivot;
				rotation = MathF.Sin(Main.GameUpdateCount * 0.07f + Side) * 0.18f;
				effects = faceRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			}
			else if (holding && !chained) {
				// the fist closes on the lantern ring with the arm coming down from above
				origin = FistPivot;
				rotation = MathHelper.PiOver2;
				effects = SpriteEffects.None;
			}
			else {
				origin = holding ? FistPivot : WristPivot;
				// the art points right; to point left it is mirrored and turned the other way about
				bool left = aim.X < 0f;
				rotation = left ? MathF.Atan2(aim.Y, -aim.X) : aim.ToRotation();
				effects = left ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			}
			Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White, rotation, origin, HandScale, effects);
			return false;
		}
	}
}
