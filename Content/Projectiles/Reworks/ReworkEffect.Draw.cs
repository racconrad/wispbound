using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Reworks;

public partial class ReworkEffect
{
	private (Color Color, int Dust) Look => Tone switch {
		EffectTone.Blood => (new Color(220, 30, 50), DustID.Blood),
		EffectTone.Steel => (new Color(200, 215, 230), DustID.Silver),
		EffectTone.Frost => (new Color(150, 220, 255), DustID.IceTorch),
		EffectTone.Grave => (new Color(120, 180, 90), DustID.GreenBlood),
		_ => (new Color(255, 225, 60), DustID.YellowTorch),
	};

	private void Appear() {
		(Color color, int dust) = Look;
		if (Kind == EffectKind.Nova) {
			SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			new RingParticle(Projectile.Center, color, 6f, 60f, 16).Emit();
			new GlowParticle(Projectile.Center, Vector2.Zero, color, 1.1f, 12).Emit();
			for (int i = 0; i < 14; i++) {
				Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
				new ShardParticle(Projectile.Center, way * Main.rand.NextFloat(3f, 8f), color, 0.8f, 26, 0.92f, 0.2f).Emit();
				Dust.NewDustPerfect(Projectile.Center, dust, way * Main.rand.NextFloat(1f, 5f), 0, default, 1.5f).noGravity = true;
			}
		}
		else if (Kind == EffectKind.Zone) new RingParticle(Projectile.Center, color, 8f, 48f, 24).Emit();
	}

	private void Shed() {
		(Color color, int dust) = Look;
		switch (Kind) {
			case EffectKind.Seeker:
				Dust.NewDustPerfect(Projectile.Center, dust, -Projectile.velocity * 0.15f, 0, default, 1.3f).noGravity = true;
				if (Age % 3f == 0f) new GlowParticle(Projectile.Center, Vector2.Zero, color, 0.4f, 14).Emit();
				break;
			case EffectKind.Wave:
				for (int i = 0; i < 4; i++)
					Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-14f, 14f), 0f), DustID.Stone,
						new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(2f, 7f)), 0, default, 1.5f);
				new SparkParticle(Projectile.Bottom, new Vector2(0f, -Main.rand.NextFloat(3f, 9f)), color, 1f, 14, 0.9f).Emit();
				break;
			case EffectKind.Zone:
				// Stalks reaching up out of the patch.
				for (int i = 0; i < 2; i++)
					Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-45f, 45f), 0f), dust,
						new Vector2(0f, -Main.rand.NextFloat(1f, 4f)), 40, default, 1.4f).noGravity = true;
				break;
			case EffectKind.Orbit:
				for (int i = 0; i < 4; i++)
					if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Flake(i), dust, Vector2.Zero, 60, default, 1f).noGravity = true;
				break;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Kind != EffectKind.Orbit) return false;
		Main.instance.LoadProjectile(ProjectileID.NorthPoleSnowflake);
		Texture2D texture = TextureAssets.Projectile[ProjectileID.NorthPoleSnowflake].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[ProjectileID.NorthPoleSnowflake]);
		for (int i = 0; i < 4; i++)
			Main.EntitySpriteDraw(texture, Flake(i) - Main.screenPosition, frame, Color.White, Age * 0.2f, frame.Size() / 2f, 1f, SpriteEffects.None);
		return false;
	}
}
