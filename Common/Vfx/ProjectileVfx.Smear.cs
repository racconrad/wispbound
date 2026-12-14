using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.Vfx;

// Smear frames: fast projectiles leave fading copies of their sprite along the path they just took, so speed reads
// as motion instead of teleporting.
public sealed partial class ProjectileVfx
{
	private void DrawSmear(Projectile p) {
		float speed = p.velocity.Length();
		// Projectiles that keep their own position history already draw afterimages.
		if (speed < 8f || trail.Count < 5 || p.minion || ProjectileID.Sets.TrailingMode[p.type] >= 0 || ProjectileID.Sets.IsAWhip[p.type]) return;
		// A projectile that draws itself picks its own frame from its own sheet: copying its texture would show the
		// whole sheet. Same for sheets whose frames were never declared (their shape gives them away).
		if (p.ModProjectile != null && Shine.DrawsItself(p.ModProjectile.GetType(), typeof(Terraria.ModLoader.ModProjectile))) return;
		Texture2D texture = TextureAssets.Projectile[p.type].Value;
		int frames = System.Math.Max(1, Main.projFrames[p.type]);
		if (frames == 1 && (texture.Height > texture.Width * 1.6f || texture.Width > texture.Height * 1.6f)) return;
		Rectangle frame = texture.Frame(1, frames, 0, p.frame % frames);
		if (frame.Width < 6 || frame.Height < 6) return;
		SpriteEffects flip = p.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		for (int i = 4; i >= 2; i -= 2) {
			float fade = (1f - i / 6f) * 0.45f * p.Opacity;
			// Alpha zero: the copies add light rather than stacking opaque sprites.
			Color color = Color.Lerp(Tint(p), Color.White, 0.4f) with { A = 0 } * fade;
			Main.EntitySpriteDraw(texture, trail.Sample(i) - Main.screenPosition, frame, color, p.rotation, frame.Size() * 0.5f,
				p.scale, flip);
		}
	}
}
