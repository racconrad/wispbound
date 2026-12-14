using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// A marble snake she spits: it arcs down and, where it hits the floor, a snake bursts up.
public sealed class InnocentSnakeSpit : ModProjectile
{
	public override string Texture => LastInnocent.Art + "InnocentSnake";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.tileCollide = true;
		Projectile.timeLeft = 240;
	}

	public override void AI() {
		Projectile.velocity.Y = System.MathF.Min(Projectile.velocity.Y + 0.3f, 14f);
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		if (Main.dedServ) return;
		new WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.1f, LastInnocent.GoldLight, 2.5f, 14).Emit();
		if (Main.rand.NextBool(3)) new SmokeParticle(Projectile.Center, -Projectile.velocity * 0.05f, new Color(220, 215, 200) * 0.6f, 0.3f, 0.7f, 20).Emit();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Main.netMode != NetmodeID.MultiplayerClient)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Bottom + new Vector2(0f, -28f), Vector2.Zero,
				ModContent.ProjectileType<InnocentSnakeBite>(), Projectile.damage, 0f, Main.myPlayer, 0f, 22f);
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.6f, Volume = 0.5f }, Projectile.Center);
			for (int i = 0; i < 6; i++)
				Dust.NewDustPerfect(Projectile.Bottom, DustID.Marble, new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 3f)));
		}
		return true;
	}

	// One pose aimed along its flight: cycling the rising frames while it flies read as a broken wave.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		int h = tex.Height / 4;
		Rectangle source = new(0, 0, tex.Width, h);
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		Main.spriteBatch.Draw(tex, at, source, Color.White, Projectile.rotation, source.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		return false;
	}
}
