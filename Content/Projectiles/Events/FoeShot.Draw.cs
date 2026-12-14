using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Events;

public partial class FoeShot
{
	public override bool PreDraw(ref Color lightColor) {
		int sprite = (int)Projectile.ai[0];
		Main.instance.LoadProjectile(sprite);
		Texture2D texture = TextureAssets.Projectile[sprite].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[sprite], 0, (int)(Main.GameUpdateCount / 5 % (ulong)Main.projFrames[sprite]));
		Vector2 center = Projectile.Center - Main.screenPosition;
		if (Waiting) {
			// The warning: a ring closing on the spot.
			float progress = Projectile.localAI[0] / Math.Max(1f, Delay);
			Texture2D ring = VanillaVfx.Texture(VanillaVfx.Ring);
			Main.spriteBatch.Draw(ring, center, null, new Color(255, 120, 80, 0) * (0.3f + 0.6f * progress), 0f, ring.Size() * 0.5f,
				MathHelper.Lerp(0.45f, 0.12f, progress), SpriteEffects.None, 0f);
		}
		if (Kind == Flight.Pop && !Waiting) return false;
		// Long sprites point where they go; the thrown ones tumble.
		bool long_ = frame.Height > frame.Width * 1.5f;
		float rotation = long_ && Projectile.velocity != Vector2.Zero ? Projectile.velocity.ToRotation() + MathHelper.PiOver2
			: Kind is Flight.Bouncer or Flight.Boomerang or Flight.Roller or Flight.Arc ? Projectile.localAI[0] * 0.2f : 0f;
		Main.spriteBatch.Draw(texture, center, frame, Color.White * (Waiting ? 0.6f : 1f), rotation, frame.Size() * 0.5f,
			Projectile.scale, SpriteEffects.None, 0f);
		return false;
	}
}
