using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Reworks;

// Built from the game's own sprites, so each blow looks like Terraria's, with a glow of its colour.
public partial class ReworkEffect
{
	private VfxTrail trail;

	private (Color Color, int Dust) Look => Tone switch {
		EffectTone.Blood => (new Color(220, 30, 50), DustID.Blood),
		EffectTone.Steel => (new Color(200, 215, 230), DustID.Silver),
		EffectTone.Frost => (new Color(150, 220, 255), DustID.IceTorch),
		EffectTone.Grave => (new Color(120, 180, 90), DustID.GreenBlood),
		EffectTone.Violet => (new Color(180, 110, 255), DustID.PurpleTorch),
		_ => (new Color(255, 225, 60), DustID.YellowTorch),
	};

	private void Appear() {
		(Color color, int dust) = Look;
		if (Kind == EffectKind.Nova) {
			SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			for (int i = 0; i < 18; i++)
				Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.5f);
		}
		else if (Kind == EffectKind.Zone) new RingParticle(Projectile.Center, color, 8f, 48f, 24).Emit();
	}

	private void Shed() {
		(Color color, int dust) = Look;
		Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.5f);
		switch (Kind) {
			case EffectKind.Seeker:
				trail.Record(Projectile.Center);
				if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, dust, -Projectile.velocity * 0.15f, 0, default, 1.2f).noGravity = true;
				break;
			case EffectKind.Wave:
				Upheave();
				break;
			case EffectKind.Zone:
				if (Main.rand.NextBool(2))
					Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-45f, 45f), 0f), dust,
						new Vector2(0f, -Main.rand.NextFloat(1f, 3f)), 40, default, 1.2f).noGravity = true;
				break;
			case EffectKind.Orbit:
				for (int i = 0; i < 4; i++)
					if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Flake(i), dust, Vector2.Zero, 60, default, 1f).noGravity = true;
				break;
		}
	}

	// The floor itself breaks up along the wave, in its own material.
	private void Upheave() {
		int x = (int)(Projectile.Center.X / 16f), y = (int)((Projectile.Bottom.Y + 4f) / 16f);
		if (!WorldGen.InWorld(x, y, 2) || !WorldGen.SolidTile(x, y)) return;
		for (int i = 0; i < 4; i++) {
			int index = WorldGen.KillTile_MakeTileDust(x, y, Main.tile[x, y]);
			if (index >= Main.maxDust) continue;
			Dust chip = Main.dust[index];
			chip.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), -Main.rand.NextFloat(3f, 8f));
			chip.scale = 1.6f;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		Color color = Look.Color;
		switch (Kind) {
			case EffectKind.Nova:
				Drops(lightColor, color);
				break;
			case EffectKind.Seeker:
				Flying(lightColor, color);
				break;
			case EffectKind.Orbit:
				for (int i = 0; i < 4; i++) Sprite(ProjectileID.NorthPoleSnowflake, Flake(i), Color.White, Age * 0.2f, color);
				break;
			case EffectKind.Zone:
				Patch(lightColor, color);
				break;
		}
		return false;
	}

	// Drops of blood rain thrown out in a ring.
	private void Drops(Color light, Color glow) {
		float spread = Math.Min(1f, Age / 16f);
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, glow, 40f + 50f * spread, 0.6f * (1f - spread));
		Main.instance.LoadProjectile(ProjectileID.BloodRain);
		Texture2D drop = TextureAssets.Projectile[ProjectileID.BloodRain].Value;
		for (int i = 0; i < 12; i++) {
			float angle = i * MathHelper.TwoPi / 12f;
			Main.EntitySpriteDraw(drop, Projectile.Center + angle.ToRotationVector2() * (10f + 42f * spread) - Main.screenPosition, null,
				Color.Lerp(light, Color.White, 0.5f) * (1f - spread * spread), angle - MathHelper.PiOver2, drop.Size() / 2f, 1f, SpriteEffects.None);
		}
	}

	private void Flying(Color light, Color glow) {
		if (Tone != EffectTone.Steel) {
			Sprite(ProjectileID.BloodRain, Projectile.Center, Color.White, Projectile.velocity.ToRotation() - MathHelper.PiOver2, glow);
			return;
		}
		Main.instance.LoadProjectile(ProjectileID.ChainKnife);
		Texture2D knife = TextureAssets.Projectile[ProjectileID.ChainKnife].Value;
		for (int i = Math.Min(trail.Count, 6) - 1; i >= 1; i--)
			Main.EntitySpriteDraw(knife, trail.Sample(i) - Main.screenPosition, null, glow with { A = 30 } * (0.5f * (1f - i / 6f)),
				(Age - i) * 0.5f, knife.Size() / 2f, 1f, SpriteEffects.None);
		Sprite(ProjectileID.ChainKnife, Projectile.Center, light, Age * 0.5f, glow);
	}

	// Arms clawing up out of the grave, or peels left spinning on the floor.
	private void Patch(Color light, Color glow) {
		float rise = Math.Min(1f, Math.Min(Age, Projectile.timeLeft) / 14f);
		for (int i = -1; i <= 1; i++) {
			Vector2 foot = Projectile.Bottom + new Vector2(i * 30f, 0f);
			if (Tone == EffectTone.Grave) {
				Main.instance.LoadItem(ItemID.ZombieArm);
				Texture2D arm = TextureAssets.Item[ItemID.ZombieArm].Value;
				float sway = MathF.Sin(Age * 0.18f + i * 2f);
				// The sprite lies diagonally, grip at the lower left.
				Main.EntitySpriteDraw(arm, foot - new Vector2(0f, rise * 16f + sway * 3f) - Main.screenPosition, null, light,
					-MathHelper.PiOver4 + sway * 0.2f, arm.Size() / 2f, 1f, SpriteEffects.None);
			}
			else Sprite(ProjectileID.Bananarang, foot - new Vector2(0f, rise * 10f), light, Age * 0.25f + i, glow);
		}
	}

	private static void Sprite(int type, Vector2 at, Color color, float rotation, Color glow) {
		Main.instance.LoadProjectile(type);
		Texture2D texture = TextureAssets.Projectile[type].Value;
		Rectangle frame = texture.Frame(1, Math.Max(1, Main.projFrames[type]));
		VfxTextures.Bloom(Main.spriteBatch, at - Main.screenPosition, glow, Math.Max(frame.Width, frame.Height) + 12f, 0.45f);
		Main.EntitySpriteDraw(texture, at - Main.screenPosition, frame, color, rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
	}
}
