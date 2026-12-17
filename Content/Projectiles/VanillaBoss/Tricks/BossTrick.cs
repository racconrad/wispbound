using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// A boss shot that moves its own way. It wears one of the game's sprites and hurts nothing while it still warns.
public abstract class BossTrick : ModProjectile
{
	protected int Age => (int)Projectile.localAI[0];
	protected virtual int Warn => 30;
	protected virtual int Life => 240;
	// The vanilla projectile whose animation frames the sprite has, when it has more than one.
	protected virtual int FramesFrom => 0;
	protected virtual Color Tint => Color.White;

	public override void SetStaticDefaults() {
		if (FramesFrom > 0) Main.projFrames[Type] = Main.projFrames[FramesFrom];
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
	}

	public override bool? CanDamage() => Age < Warn ? false : null;

	// Those that touch the ground use platforms as floor too.
	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
		fallThrough = false;
		return true;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		Move();
		if (Main.projFrames[Type] > 1 && Age % 5 == 0) Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
	}

	protected abstract void Move();

	protected void Draw(Vector2 at, float rotation, float opacity) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
		Main.EntitySpriteDraw(texture, at - Main.screenPosition, frame, Tint * opacity, rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
	}

	public override bool PreDraw(ref Color lightColor) {
		Draw(Projectile.Center, Projectile.rotation, Age < Warn ? 0.45f : 1f);
		return false;
	}
}
