using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// How a dart looks while it waits and while it flies.
	public partial class BossDart
	{
		// Waiting: a ring that tightens and motes drifting the way it will go. Flying: a bright head and a glowing tail.
		public override bool PreDraw(ref Color lightColor) {
			Vector2 center = Projectile.Center - Main.screenPosition;
			Color tint = Look.Tint;
			if (IsGel || IsRuby) {
				DrawBody(center, Color.White);
				return false;
			}
			if (Waiting) {
				float progress = Projectile.localAI[0] / System.Math.Max(1f, Projectile.ai[1]);
				Vector2 dir = Projectile.ai[2] > 0f
					? (Main.player[Player.FindClosest(Projectile.Center, 1, 1)].Center - Projectile.Center).SafeNormalize(Vector2.UnitY).RotatedBy(spread)
					: Projectile.velocity.SafeNormalize(Vector2.Zero);
				if (dir != Vector2.Zero) WarnLine.Draw(Main.spriteBatch, center, center + dir * (Projectile.velocity.Y > 1f ? 520f : IsGel ? 220f : 420f), tint, 0.3f + 0.7f * progress);
				Texture2D ring = VanillaVfx.Texture(VanillaVfx.Ring);
				Main.spriteBatch.Draw(ring, center, null, tint * (0.35f + 0.5f * progress), 0f, ring.Size() * 0.5f,
					MathHelper.Lerp(0.45f, 0.14f, progress), SpriteEffects.None, 0f);
			}
			else {
				// The tail follows the real path, tapering as it ages; the faster the dart, the longer it is.
				Vector2 from = center;
				int length = Projectile.oldPos.Length;
				for (int i = 0; i < length; i++) {
					if (Projectile.oldPos[i] == Vector2.Zero) break;
					Vector2 to = Projectile.oldPos[i] + Projectile.Size * 0.5f - Main.screenPosition;
					float k = 1f - i / (float)length;
					VfxArt.Line(Main.spriteBatch, from, to, tint, 16f * Glow * k, 0.5f * k);
					VfxArt.Line(Main.spriteBatch, from, to, Color.White, 5f * Glow * k, 0.55f * k);
					from = to;
				}
				VfxTextures.Bloom(Main.spriteBatch, center, tint, 26f * Glow, 0.5f);
			}
			if (Charged) {
				VfxTextures.Bloom(Main.spriteBatch, center, tint, 40f, 0.6f);
				VfxTextures.Bloom(Main.spriteBatch, center, Color.White, 12f, 0.7f);
			}
			DrawBody(center, Color.White);
			return false;
		}

		private void DrawBody(Vector2 center, Color color) {
			if (Painted) {
				DrawPainted();
				return;
			}
			DartStyle style = Look;
			Texture2D texture;
			Rectangle frame;
			float rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (style.Npc > 0) {
				Main.instance.LoadNPC(style.Npc);
				texture = TextureAssets.Npc[style.Npc].Value;
				frame = texture.Frame(1, Main.npcFrameCount[style.Npc]);
				rotation -= MathHelper.Pi;
			}
			else {
				Main.instance.LoadProjectile(style.Projectile);
				texture = TextureAssets.Projectile[style.Projectile].Value;
				frame = texture.Frame(1, Main.projFrames[style.Projectile]);
				if (style.Look == DartLook.Spin) rotation = Projectile.localAI[0] * 0.25f;
				if (style.Look == DartLook.Upright) rotation = 0f;
			}
			SpriteEffects flip = style.Look == DartLook.Upright && Projectile.velocity.X > 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Main.spriteBatch.Draw(texture, center, frame, color, rotation, frame.Size() * 0.5f, 1f, flip, 0f);
		}
	}
}
