using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// A see-through copy of a boss. With no velocity it only marks where the real one is about to appear;
// with velocity it hangs for a moment and then flies through. ai[0]: boss type, ai[1]: ticks it hangs.
public class BossGhost : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	private bool Marker => Projectile.velocity == Vector2.Zero;
	private bool Waiting => Projectile.localAI[0] <= Projectile.ai[1];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 60;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 300;
	}

	public override bool ShouldUpdatePosition() => !Waiting;

	public override bool? CanDamage() => Marker || Waiting ? false : null;

	public override void AI() {
		Projectile.localAI[0]++;
		if (Projectile.localAI[0] > Projectile.ai[1] + (Marker ? 0 : 140)) Projectile.Kill();
	}

	public override bool PreDraw(ref Color lightColor) {
		int type = (int)Projectile.ai[0];
		Main.instance.LoadNPC(type);
		Texture2D texture = TextureAssets.Npc[type].Value;
		int frames = Main.npcFrameCount[type];
		Rectangle frame = new(0, texture.Height / frames * (frames - 1), texture.Width, texture.Height / frames);
		float appear = MathHelper.Clamp(Projectile.localAI[0] / 20f, 0f, 1f);
		Color color = new Color(255, 130, 150, 120) * (appear * (Marker ? 0.45f : Waiting ? 0.55f : 0.85f));
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, 0f, frame.Size() * 0.5f, 1f, SpriteEffects.None);
		return false;
	}
}
