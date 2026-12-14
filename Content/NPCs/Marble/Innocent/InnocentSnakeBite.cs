using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// Marble snakes that burst from the floor at a marked spot. Placed by its bottom on the floor.
// ai[0] 0: one snake (the ones her spat snakes leave where they land); 1: a fist of five snakes rising together in a fan.
// ai[1]: warning ticks (0 for the default).
public sealed class InnocentSnakeBite : ModProjectile
{
	private const int DefaultWarn = 45, Bite = 28, FistSnakes = 5;
	public override string Texture => LastInnocent.Art + "InnocentSnake";
	private bool Fist => Projectile.ai[0] == 1f;
	private int Warn => Projectile.ai[1] > 0f ? (int)Projectile.ai[1] : DefaultWarn;
	private float Age => Projectile.localAI[0];

	public override void SetDefaults() {
		Projectile.width = 32;
		Projectile.height = 56;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override void OnSpawn(IEntitySource source) {
		if (!Fist) return;
		Vector2 bottom = Projectile.Bottom;
		Projectile.width = 110;
		Projectile.height = 90;
		Projectile.Bottom = bottom;
	}

	public override bool CanHitPlayer(Player target) => Age >= Warn;

	public override void AI() {
		Projectile.localAI[0]++;
		Projectile.velocity = Vector2.Zero;
		if (Age >= Warn + Bite + (Fist ? 10 : 0)) { Projectile.Kill(); return; }
		if (Age < Warn && !Main.dedServ && Age % 10 == 0 && Fist) VfxShake.At(Projectile.Bottom, 1.5f);
		if (Age < Warn && !Main.dedServ && Main.rand.NextBool(Fist ? 3 : 5))
			new GlowParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-1f, 1f) * Projectile.width * 0.5f, 0f), new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.5f)),
				LastInnocent.GoldLight, 0.4f, 24).Emit();
		if (Age < Warn && !Main.dedServ && Main.rand.NextBool(Fist ? 2 : 4))
			Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-1f, 1f) * Projectile.width * 0.5f, 0f), DustID.Marble,
				new Vector2(0f, -Main.rand.NextFloat(1f, 2.5f)), 0, default, 0.9f);
		if ((int)Age != Warn || Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.NPCHit41 with { Pitch = Fist ? -0.1f : 0.4f }, Projectile.Center);
		SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.3f, Volume = Fist ? 0.9f : 0.6f }, Projectile.Bottom);
		ImpactVfx.Hit(Projectile.Bottom, LastInnocent.GoldLight, new Color(225, 225, 235), Fist ? 1.4f : 0.9f, -Vector2.UnitY);
		VfxShake.Directional(Projectile.Bottom, Vector2.UnitY, Fist ? 6f : 3f);
		float power = Fist ? 1.4f : 0.8f;
		new RingParticle(Projectile.Bottom, LastInnocent.GoldLight, 10f, (Fist ? 160f : 80f), 20, 0f, new Vector2(1f, 0.35f)).Emit();
		new SheetParticle(VfxSheet.Dust, 0, VfxSheet.Dust.Frames, Projectile.Bottom + new Vector2(0f, 2f), Vector2.Zero, 0f, 30, new Color(220, 215, 200) * 0.25f, 1f, 0f, true).Emit();
		for (int i = 0; i < (Fist ? 5 : 2); i++)
			new SheetParticle(VfxSheet.Debris, Main.rand.Next(VfxSheet.Debris.Frames), 1, Projectile.Bottom,
				new Vector2(Main.rand.NextFloat(-1f, 1f), -1f).SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(4f, 8f) * power,
				Main.rand.NextFloat(6.28f), 30, new Color(230, 228, 240), 0.96f, 0.28f).Emit();
		for (int i = 0; i < (Fist ? 6 : 3); i++)
			new ShardParticle(Projectile.Bottom, new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(3f, 7f)) * power, LastInnocent.GoldLight, 1f, 30, 0.94f, 0.12f).Emit();
		if (Fist) GroundCrack.Open(Projectile.Bottom, LastInnocent.GoldLight, true, 1);
		for (int i = 0; i < (Fist ? 24 : 10); i++)
			Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-1f, 1f) * Projectile.width * 0.4f, 0f), DustID.Marble,
				new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(2f, 6f)), 0, default, 1.2f);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Warn) {
			float p = Age / Warn;
			float radius = (Fist ? 60f : 18f) + 10f * (1f - p);
			PixelShapes.Ring(Main.spriteBatch, Projectile.Bottom, radius, new Vector2(1f, 0.3f), LastInnocent.GoldLight with { A = 0 } * (0.3f + 0.6f * p));
			if (Fist) PixelShapes.Ring(Main.spriteBatch, Projectile.Bottom, radius * p, new Vector2(1f, 0.3f), Color.White with { A = 0 } * (0.5f * p));
			return false;
		}
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		int h = tex.Height / 4;
		float t = Age - Warn;
		float rise = System.MathF.Min(1f, t / 6f);
		Vector2 at = Projectile.Bottom - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		int count = Fist ? FistSnakes : 1;
		for (int i = 0; i < count; i++) {
			// The fist opens like fingers: the outer snakes lean out further and rise a little later.
			float k = count == 1 ? 0f : i / (float)(count - 1) * 2f - 1f;
			float own = System.MathF.Min(1f, System.MathF.Max(0f, t - System.MathF.Abs(k) * 4f) / 6f);
			int frame = ((int)t / 6 + i) % 4;
			Rectangle source = new(0, frame * h, tex.Width, (int)(h * (Fist ? own : rise)) / 2 * 2);
			if (source.Height <= 0) continue;
			Vector2 foot = at + new Vector2(k * 34f, System.MathF.Abs(k) * 6f);
			Main.spriteBatch.Draw(tex, foot, source, Color.White, k * 0.55f, new Vector2(tex.Width * 0.5f, source.Height), 1f,
				k > 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}
		return false;
	}
}
