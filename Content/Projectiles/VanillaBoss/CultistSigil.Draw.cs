using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

public partial class CultistSigil
{
	private static readonly (Color Color, int Sign)[] Signs = {
		(new Color(255, 140, 50), ProjectileID.CultistBossFireBall),
		(new Color(130, 220, 255), ProjectileID.CultistBossIceMist),
		(new Color(190, 140, 255), ProjectileID.CultistBossLightningOrb),
		(new Color(255, 80, 200), 0),
	};

	private static void Thick(SpriteBatch batch, Vector2 from, Vector2 to, Color color) {
		Vector2 side = (to - from).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 2f;
		PixelShapes.Line(batch, from + side, to + side, color * 0.45f);
		PixelShapes.Line(batch, from - side, to - side, color * 0.45f);
		PixelShapes.Line(batch, from, to, Color.Lerp(color, Color.White, 0.5f));
	}

	private static void Loop(SpriteBatch batch, Vector2 centre, float radius, int sides, int skip, float turn, Color color) {
		for (int i = 0; i < sides; i++)
			Thick(batch, centre + (turn + i * MathHelper.TwoPi / sides).ToRotationVector2() * radius,
				centre + (turn + (i + skip) * MathHelper.TwoPi / sides).ToRotationVector2() * radius, color);
	}

	// A filled circle, two rings of runes and a five-pointed star, drawn in as the spell gathers.
	private void Seal(SpriteBatch batch) {
		float grown = MathHelper.Clamp(Age / 24f, 0f, 1f), radius = Radius * grown;
		float fade = Bursting ? 1f - (Age - Ticks) / (float)Burst : 1f;
		Vector2 centre = Projectile.Center;
		Color color = (Bursting ? Color.Lerp(Tone, Color.White, 0.5f) : Tone) * fade;
		PixelShapes.Disc(batch, centre, radius, color * (Bursting ? 0.5f : 0.22f), !Bursting);
		foreach (float off in new[] { 0f, 4f, -10f })
			PixelShapes.Ring(batch, centre, radius + off, Vector2.One, color);
		PixelShapes.Ring(batch, centre, radius * 0.38f, Vector2.One, color * 0.7f);
		for (int i = 0; i < 24; i++) {
			Vector2 way = (i * MathHelper.TwoPi / 24f - Age * 0.015f).ToRotationVector2();
			PixelShapes.Line(batch, centre + way * (radius - 10f), centre + way * (radius - (i % 3 == 0 ? 0f : 5f)), color);
		}
		for (int i = 0; i < 5; i++) Thick(batch, Point(centre, Age, i, radius), Point(centre, Age, i + 2, radius), color);
		for (int i = 0; i < 5; i++) PixelShapes.Disc(batch, Point(centre, Age, i, radius), 4f + 2f * MathF.Sin(Age * 0.2f + i), color);
		Loop(batch, centre, radius * 0.38f, 5, 1, -Age * 0.04f, color * 0.8f);
		// A trap shows when it will go off: a ring closing on it.
		if (Mode == Trap && !Bursting)
			PixelShapes.Ring(batch, centre, MathHelper.Lerp(radius * 2f, radius, Age / (float)Ticks), Vector2.One, Color.White * (Age / (float)Ticks));
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Mode == Trap) Illusion();
		else if (Mode > Trap) Sign();
		return false;
	}

	// A see-through copy of him with its own echoes, raising its hands, clearer the closer the burst is.
	private void Illusion() {
		Main.instance.LoadNPC(NPCID.CultistBoss);
		Texture2D texture = TextureAssets.Npc[NPCID.CultistBoss].Value;
		int frames = Main.npcFrameCount[NPCID.CultistBoss];
		float charge = MathHelper.Clamp(Age / (float)Ticks, 0f, 1f);
		Rectangle frame = texture.Frame(1, frames, 0, Math.Min(frames - 1, 4 + Age / 8 % 3));
		float fade = Bursting ? 1f - (Age - Ticks) / (float)Burst : 1f;
		Vector2 at = Projectile.Center - Main.screenPosition + new Vector2(0f, MathF.Sin(Age * 0.12f) * 4f);
		for (int side = -1; side <= 1; side += 2)
			Main.spriteBatch.Draw(texture, at + new Vector2(side * 34f * (1f - charge), 0f), frame, Tone * (0.25f * fade), 0f,
				frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		Main.spriteBatch.Draw(texture, at, frame, Color.Lerp(Tone, Color.White, charge * 0.6f) * ((0.3f + 0.55f * charge) * fade), 0f,
			frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}

	// What is coming, held over his head.
	private void Sign() {
		int sprite = Signs[Kind].Sign;
		Vector2 at = Projectile.Center - Main.screenPosition - new Vector2(0f, 150f + MathF.Sin(Age * 0.1f) * 4f);
		VfxTextures.Bloom(Main.spriteBatch, at, Tone, 46f, 0.6f);
		if (sprite == 0) {
			Main.instance.LoadNPC(NPCID.CultistBoss);
			Texture2D cultist = TextureAssets.Npc[NPCID.CultistBoss].Value;
			Rectangle one = cultist.Frame(1, Main.npcFrameCount[NPCID.CultistBoss]);
			for (int i = -1; i <= 1; i++)
				Main.spriteBatch.Draw(cultist, at + new Vector2(i * 34f, 0f), one, Tone * 0.7f, 0f, one.Size() / 2f, 1f, SpriteEffects.None, 0f);
			return;
		}
		Main.instance.LoadProjectile(sprite);
		Texture2D texture = TextureAssets.Projectile[sprite].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[sprite], 0, Age / 6 % Main.projFrames[sprite]);
		Main.spriteBatch.Draw(texture, at, frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}
}
