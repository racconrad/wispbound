using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Reworks;

// Dust, rubble and light of each blow; the sprites are in ReworkEffect.Sprites.
public partial class ReworkEffect
{
	private VfxTrail trail;

	// The game sprite a tone is built from, its dust, a second dust to mix in, and its light.
	private readonly record struct Palette(int Sprite, int Dust, int Accent, Color Glow);

	private Palette Look => Tone switch {
		EffectTone.Blood => new(ProjectileID.BloodRain, DustID.Blood, DustID.RedTorch, new Color(220, 30, 50)),
		EffectTone.Steel => new(ProjectileID.ChainKnife, DustID.Silver, DustID.WhiteTorch, new Color(200, 215, 230)),
		EffectTone.Frost => new(ProjectileID.NorthPoleSnowflake, DustID.IceTorch, DustID.Snow, new Color(150, 220, 255)),
		EffectTone.Grave => new(ProjectileID.Bullet, DustID.GreenBlood, DustID.GreenTorch, new Color(120, 180, 90)),
		EffectTone.Violet => new(ProjectileID.AmethystBolt, DustID.PurpleTorch, DustID.Shadowflame, new Color(180, 110, 255)),
		_ => new(ProjectileID.Bananarang, DustID.YellowTorch, DustID.Gold, new Color(255, 225, 60)),
	};

	private void Appear() {
		Palette look = Look;
		switch (Kind) {
			case EffectKind.Nova:
				SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
				Ring(Projectile.Center, 0f, 7f, 24, 1.6f);
				for (int i = 0; i < 12; i++)
					Dust.NewDustPerfect(Projectile.Center, look.Accent, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.3f);
				break;
			case EffectKind.Orbit:
				Ring(Projectile.Center, Reach, 2f, 16, 1.2f);
				break;
			case EffectKind.Seeker:
				for (int i = 0; i < 6; i++)
					Dust.NewDustPerfect(Projectile.Center, look.Dust, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f).noGravity = true;
				break;
			case EffectKind.Wave:
				Chips(Projectile.Bottom, 8, 7f, 1.8f);
				break;
			default:
				Spray();
				break;
		}
	}

	private void Shed() {
		Palette look = Look;
		Lighting.AddLight(Projectile.Center, look.Glow.ToVector3() * 0.5f);
		switch (Kind) {
			case EffectKind.Seeker:
				trail.Record(Projectile.Center);
				Dust.NewDustPerfect(Projectile.Center, Main.rand.NextBool(3) ? look.Accent : look.Dust, -Projectile.velocity * 0.1f, 0, default, 1.2f).noGravity = true;
				break;
			case EffectKind.Wave:
				Upheave();
				break;
			case EffectKind.Zone:
				Rise(look);
				break;
			case EffectKind.Orbit:
				for (int i = 0; i < 4; i++) {
					if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Flake(i), look.Dust, Vector2.Zero, 0, default, 1.1f).noGravity = true;
					if (Main.rand.NextBool(6)) Dust.NewDustPerfect(Flake(i), look.Accent, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f).noGravity = true;
				}
				break;
		}
	}

	// A ring of dust flying outward from a point, or standing at a radius around it.
	private void Ring(Vector2 at, float radius, float speed, int count, float scale) {
		for (int i = 0; i < count; i++) {
			Vector2 way = (i * MathHelper.TwoPi / count).ToRotationVector2();
			Dust.NewDustPerfect(at + way * radius, Look.Dust, way * speed, 0, default, scale).noGravity = true;
		}
	}

	// Pieces of the floor under a point, in its own material; they fall back as rubble.
	private static void Chips(Vector2 at, int count, float lift, float scale) {
		int x = (int)(at.X / 16f), y = (int)((at.Y + 4f) / 16f);
		if (!WorldGen.InWorld(x, y, 2) || !WorldGen.SolidTile(x, y)) return;
		for (int i = 0; i < count; i++) {
			int index = WorldGen.KillTile_MakeTileDust(x, y, Main.tile[x, y]);
			if (index >= Main.maxDust) continue;
			Dust chip = Main.dust[index];
			chip.position = at + new Vector2(Main.rand.NextFloat(-8f, 8f), -Main.rand.NextFloat(0f, 4f));
			chip.velocity = new Vector2(Main.rand.NextFloat(-1.8f, 1.8f), -Main.rand.NextFloat(lift * 0.4f, lift));
			chip.scale = scale * Main.rand.NextFloat(0.8f, 1.3f);
		}
	}

	// The ground wave: a ridge of rubble thrown up as it runs, grey dust dragged behind, and sparks at its front.
	private void Upheave() {
		Palette look = Look;
		float side = System.Math.Sign(Projectile.velocity.X);
		Chips(Projectile.Bottom, 3, 8f, 1.6f);
		if (Age % 3f == 0f) Chips(Projectile.Bottom, 1, 10f, 2.4f);
		Dust.NewDustPerfect(Projectile.Bottom - new Vector2(side * 10f, 2f), DustID.Smoke,
			new Vector2(-side * Main.rand.NextFloat(0.5f, 2f), -Main.rand.NextFloat(0.5f, 1.5f)), 120, default, 1.5f).noGravity = true;
		Dust.NewDustPerfect(Projectile.Bottom + new Vector2(side * 14f, -4f), look.Dust,
			new Vector2(side * 1.5f, -Main.rand.NextFloat(1f, 4f)), 0, default, 1.2f).noGravity = true;
	}

	// The patch settling: dust over the whole width, and soil where hands claw out of a grave.
	private void Spray() {
		Palette look = Look;
		for (int i = 0; i < 14; i++)
			Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-45f, 45f), -2f), look.Dust,
				new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 3.5f)), 0, default, 1.4f).noGravity = true;
		if (Tone == EffectTone.Grave)
			for (int i = -1; i <= 1; i++) Chips(Projectile.Bottom + new Vector2(i * 30f, 0f), 6, 6f, 1.6f);
	}

	private void Rise(Palette look) {
		Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-45f, 45f), 0f), Main.rand.NextBool(3) ? look.Accent : look.Dust,
			new Vector2(0f, -Main.rand.NextFloat(1f, 3f)), 0, default, 1.2f).noGravity = true;
		if (Tone != EffectTone.Grave || Age % 4f != 0f || Age >= 16f && Projectile.timeLeft > 16) return;
		for (int i = -1; i <= 1; i++) Chips(Projectile.Bottom + new Vector2(i * 30f, 0f), 2, 5f, 1.4f);
	}
}
