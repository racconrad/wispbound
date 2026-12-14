using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx;

// Every projectile of the mod gives off real light and, when it uses its plain sprite, a faint additive copy on top. Runs alongside ProjectileVfx, which keeps trails and impacts.
public sealed class ProjectileShine : GlobalProjectile
{
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModProjectile?.Mod == Mod && entity.ModProjectile is not (global::Wispbound.Content.Projectiles.VanillaBoss.BossDart or global::Wispbound.Content.Projectiles.Caverns.KnockerRock) && !entity.minion && !entity.sentry && !entity.bobber;

	private static Color Tint(Projectile p) {
		Texture2D texture = TextureAssets.Projectile[p.type].Value;
		return Shine.Of(texture);
	}

	public override void PostAI(Projectile projectile) {
		if (projectile.Opacity > 0.1f) Shine.Light(projectile.Center, Tint(projectile), 0.6f * projectile.Opacity);
	}

	public override void PostDraw(Projectile projectile, Color lightColor) {
		if (projectile.Opacity < 0.1f || Shine.DrawsItself(projectile.ModProjectile.GetType(), typeof(ModProjectile))
			|| !VfxArt.Visible(projectile.Center, 160f)) return;
		Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
		int frames = Math.Max(1, Main.projFrames[projectile.type]);
		// an undeclared sheet would be drawn whole: only light sprites whose frame count matches their shape
		if (frames == 1 && (texture.Height > texture.Width * 1.6f || texture.Width > texture.Height * 1.6f)) return;
		Rectangle frame = texture.Frame(1, frames, 0, projectile.frame % frames);
		SpriteEffects flip = projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Shine.Overlay(Main.spriteBatch, texture, projectile.Center - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), frame,
			Tint(projectile), projectile.rotation, frame.Size() * 0.5f, projectile.scale, flip, 0.8f * projectile.Opacity, projectile.whoAmI);
	}
}
