using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Mire;

public partial class MillwheelSentry
{
	private static readonly Color Water = new(72, 176, 232);
	private static readonly Color Leaf = new(72, 168, 56);

	// The faster the wheel is wound, the more water and leaves it throws off its rim.
	private void Churn() {
		if (Main.dedServ || Main.GameUpdateCount % (ulong)(8 - (int)MathHelper.Clamp(Spin, 0f, 5f)) != 0) return;
		Vector2 out_ = (Projectile.rotation + Main.rand.Next(4) * MathHelper.PiOver2).ToRotationVector2();
		Vector2 fling = out_.RotatedBy(MathHelper.PiOver2) * (1.2f + Spin * 0.5f);
		bool leaf = Main.rand.NextBool(5);
		FlakeParticle.Spawn(leaf ? Flake.Leaf : Flake.Grain, Axle + out_ * 24f, fling, leaf ? Leaf : Water, 28, 0.14f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D tower = TextureAssets.Projectile[Type].Value;
		Texture2D wheel = ModContent.Request<Texture2D>(Texture + "_Wheel").Value;
		Main.EntitySpriteDraw(tower, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tower.Size() / 2f, 1f,
			SpriteEffects.None);
		Main.EntitySpriteDraw(wheel, Axle - Main.screenPosition, null, lightColor, Projectile.rotation, wheel.Size() / 2f, 1f,
			SpriteEffects.None);
		if (Spin > 0f)
			PixelShapes.Ring(Main.spriteBatch, Axle, 28f + MathF.Sin(Main.GameUpdateCount * 0.2f) * 2f, Vector2.One,
				Water * (Spin / 8f));
		return false;
	}
}
