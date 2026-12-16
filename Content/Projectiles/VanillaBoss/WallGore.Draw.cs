using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

public partial class WallGore
{
	private void Shed() {
		switch (Mode) {
			case Kind.Vein when Age < Warning:
				// The floor boils with blood where it is about to break.
				Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-18f, 18f), 0f), DustID.Blood,
					new Vector2(0f, -Main.rand.NextFloat(1f, 2f + 4f * Age / Warning)), 0, default, 1.5f);
				break;
			case Kind.Vein when Age == Warning:
				SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = -0.3f }, Projectile.Center);
				for (int i = 0; i < 20; i++)
					Dust.NewDustPerfect(Projectile.Center, DustID.Blood, new Vector2(Main.rand.NextFloat(-5f, 5f), -Main.rand.NextFloat(2f, 9f)), 0, default, 1.8f);
				break;
			case Kind.Chunk:
				Dust.NewDustPerfect(Projectile.Center, DustID.Blood, -Projectile.velocity * 0.1f, 0, default, 1.4f).noGravity = true;
				break;
			case Kind.Bile when Pool:
				for (int i = 0; i < 2; i++)
					Dust.NewDustPerfect(new Vector2(Projectile.position.X + Main.rand.NextFloat(Projectile.width), Projectile.Bottom.Y - 4f),
						DustID.CursedTorch, new Vector2(0f, -Main.rand.NextFloat(0.5f, 3f)), 0, default, 2f).noGravity = true;
				Lighting.AddLight(Projectile.Center, 0.5f, 0.8f, 0.1f);
				break;
			case Kind.Bile:
				Dust.NewDustPerfect(Projectile.Center, DustID.CursedTorch, -Projectile.velocity * 0.15f, 0, default, 1.8f).noGravity = true;
				break;
			case Kind.Eye:
				if (Age > 72f) Dust.NewDustPerfect(Projectile.Center, DustID.Blood, -Projectile.velocity * 0.1f, 0, default, 1.4f).noGravity = true;
				else if (Age == 60f) new GlowParticle(Projectile.Center, Vector2.Zero, new Color(255, 70, 60), 1.3f, 12).Emit();
				break;
		}
	}

	private void Burst() {
		if (Mode is Kind.Vein) return;
		SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f }, Projectile.Center);
		int dust = Mode == Kind.Bile ? DustID.CursedTorch : DustID.Blood;
		for (int i = 0; i < 16; i++)
			Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.6f).noGravity = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		switch (Mode) {
			case Kind.Vein:
				DrawVein(lightColor);
				break;
			case Kind.Eye:
				Main.instance.LoadNPC(NPCID.DemonEye);
				Texture2D eye = TextureAssets.Npc[NPCID.DemonEye].Value;
				Rectangle frame = eye.Frame(1, Main.npcFrameCount[NPCID.DemonEye], 0, (int)(Age / 6f) % Main.npcFrameCount[NPCID.DemonEye]);
				bool left = System.MathF.Cos(Projectile.rotation) < 0f;
				Main.EntitySpriteDraw(eye, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation, frame.Size() / 2f, 1f,
					left ? SpriteEffects.FlipVertically : SpriteEffects.None);
				break;
			case Kind.Chunk:
				Texture2D chunk = TextureAssets.Projectile[Type].Value;
				Main.EntitySpriteDraw(chunk, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, chunk.Size() / 2f, 1f, SpriteEffects.None);
				break;
		}
		return false;
	}

	// The game's thorn vine, reddened into a vein.
	private void DrawVein(Color light) {
		float height = Height;
		if (height <= 0f) return;
		Main.instance.LoadProjectile(ProjectileID.VilethornBase);
		Main.instance.LoadProjectile(ProjectileID.VilethornTip);
		Texture2D body = TextureAssets.Projectile[ProjectileID.VilethornBase].Value, tip = TextureAssets.Projectile[ProjectileID.VilethornTip].Value;
		Color color = light.MultiplyRGB(new Color(255, 90, 90));
		Vector2 foot = Projectile.Center - Main.screenPosition;
		int step = body.Height - 4;
		for (float up = step / 2f; up < height - tip.Height / 2f; up += step)
			Main.EntitySpriteDraw(body, foot - new Vector2(0f, up), null, color, 0f, body.Size() / 2f, 1f, SpriteEffects.None);
		Main.EntitySpriteDraw(tip, foot - new Vector2(0f, height - tip.Height / 2f), null, color, 0f, tip.Size() / 2f, 1f, SpriteEffects.None);
	}
}
