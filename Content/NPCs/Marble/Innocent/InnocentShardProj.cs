using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// A marble shard shed while she weeps. Each one keeps the frame it was given.
public sealed class InnocentShardProj : ModProjectile
{
	public override string Texture => LastInnocent.Art + "InnocentShard";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 150;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f) Projectile.frame = Main.rand.Next(6);
		Projectile.rotation += 0.15f;
		if (!Main.dedServ && Main.rand.NextBool(3))
			new Common.Vfx.Kit.WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.1f, LastInnocent.GoldLight, 2f, 14).Emit();
	}

	public override void OnKill(int timeLeft) {
		for (int i = 0; i < 4; i++) Dust.NewDustPerfect(Projectile.Center, Terraria.ID.DustID.Marble, Main.rand.NextVector2Circular(2f, 2f));
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		int h = tex.Height / 6;
		Rectangle source = new(0, Projectile.frame * h, tex.Width, h);
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		// A short gold afterimage behind it, so the turning ring reads as motion.
		for (int k = 1; k <= 3; k++)
			Main.spriteBatch.Draw(tex, at - Projectile.velocity * k * 2f, source, LastInnocent.GoldLight with { A = 0 } * (0.35f / k), Projectile.rotation - k * 0.15f,
				source.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		Main.spriteBatch.Draw(tex, at, source, Color.White, Projectile.rotation, source.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		return false;
	}
}
