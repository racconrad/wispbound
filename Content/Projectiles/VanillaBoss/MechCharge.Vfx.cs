using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

public partial class MechCharge
{
	private static readonly Color Alarm = new(255, 80, 60), Cursed = new(120, 255, 60), Steel = new(120, 126, 145);

	private Color Tone => What is Kind.Glob or Kind.Geyser ? Cursed : Alarm;

	// Lenses and probes shoot from here; the rest burst where they sit.
	private void GoOff() {
		Vector2 at = Projectile.Center;
		if (What is Kind.Lens or Kind.Probe) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 way = What == Kind.Probe ? Projectile.velocity : Main.player[Player.FindClosest(at, 1, 1)].Center - at;
				int shot = Projectile.NewProjectile(Projectile.GetSource_FromAI(), at, way.SafeNormalize(Vector2.UnitY) * 9f,
					ProjectileID.DeathLaser, Projectile.damage, 0f, Main.myPlayer);
				Main.projectile[shot].hostile = true;
				Main.projectile[shot].friendly = false;
			}
			SoundEngine.PlaySound(SoundID.Item12, at);
		}
		else if (What == Kind.Mine) SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f, Pitch = 0.2f }, at);
		else if (What == Kind.Geyser) SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.8f }, at);
		if (Main.dedServ || What == Kind.Glob) return;
		new RingParticle(at, Tone, 6f, What == Kind.Mine ? Blast : 46f, 18).Emit();
		new GlowParticle(at, Vector2.Zero, Color.White, What == Kind.Mine ? 2.4f : 1.2f, 10).Emit();
		if (What == Kind.Geyser) ColumnParticle.Spawn(at, Cursed, 24f, Lasts);
		for (int i = 0; i < (What == Kind.Mine ? 26 : 10); i++)
			new ShardParticle(at, Main.rand.NextVector2Circular(8f, 8f), i % 2 == 0 ? Tone : Steel, Main.rand.NextFloat(0.6f, 1.1f), 40, 0.94f, 0.18f).Emit();
	}

	private void Embers() {
		Vector2 at = Projectile.Center;
		Lighting.AddLight(at, Tone.ToVector3() * 0.6f);
		if (What == Kind.Glob) {
			Vector2 spread = Live ? new Vector2(Main.rand.NextFloat(-Patch, Patch), 4f) : Main.rand.NextVector2Circular(6f, 6f);
			Dust.NewDustPerfect(at + spread, DustID.CursedTorch, new Vector2(0f, -Main.rand.NextFloat(0.5f, 3f)), 0, default, 1.8f).noGravity = true;
		}
		else if (What == Kind.Geyser && Live) {
			for (int i = 0; i < 4; i++)
				Dust.NewDustPerfect(at + new Vector2(Main.rand.NextFloat(-24f, 24f), -Main.rand.NextFloat(0f, ColumnHeight)), DustID.CursedTorch,
					new Vector2(0f, -Main.rand.NextFloat(3f, 9f)), 0, default, 2.2f).noGravity = true;
		}
		else if (!Live && Age > Travel && Age % 3 == 0) {
			Vector2 from = at + Main.rand.NextVector2CircularEdge(46f, 46f);
			new SparkParticle(from, (at - from) / 14f, Tone, 0.8f, 14, 1f).Emit();
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch batch = Main.spriteBatch;
		Vector2 at = Projectile.Center;
		float pulse = Age % (Charged > 0.6f ? 6 : 14) < (Charged > 0.6f ? 3 : 7) ? 1f : 0.45f;
		switch (What) {
			case Kind.Mine when !Live:
				MoonPixels.Disc(batch, at, 12f, Steel);
				MoonPixels.Disc(batch, at, 6f, Alarm * pulse);
				if (!Moving) MoonPixels.Ring(batch, at, Blast, Vector2.One, Alarm * (0.25f + 0.5f * Charged));
				break;
			case Kind.Glob:
				if (Live)
					for (int i = -2; i <= 2; i++)
						MoonPixels.Disc(batch, at + new Vector2(i * 13f, 0f), 9f + (Age / 3 + i * i) % 4 * 2f, Cursed * 0.8f);
				else {
					MoonPixels.Disc(batch, at, 14f, Cursed * 0.7f);
					MoonPixels.Disc(batch, at, 7f, Color.White * 0.8f);
				}
				break;
			case Kind.Geyser:
				if (Live)
					for (float y = 0f; y < ColumnHeight; y += 12f)
						MoonPixels.Disc(batch, at + new Vector2(((Age + (int)y) / 6 % 3 - 1) * 4f, -y), 26f - 14f * y / ColumnHeight, Cursed * 0.6f);
				else {
					MoonPixels.Ring(batch, at, 30f, new Vector2(1f, 0.3f), Cursed * pulse);
					MoonPixels.Line(batch, at, at - new Vector2(0f, ColumnHeight * Charged), Cursed * 0.35f);
				}
				break;
			case Kind.Lens:
				MoonPixels.Ring(batch, at, MathHelper.Lerp(42f, 14f, Charged), Vector2.One, Alarm);
				MoonPixels.Star(batch, at, 8f + 10f * Charged, Alarm * pulse, Age * 0.08f);
				if (Charged > 0.6f)
					MoonPixels.Line(batch, at, at + (Main.player[Player.FindClosest(at, 1, 1)].Center - at).SafeNormalize(Vector2.UnitY) * 120f, Alarm * 0.6f);
				break;
			case Kind.Probe:
				Main.instance.LoadNPC(NPCID.Probe);
				Texture2D probe = TextureAssets.Npc[NPCID.Probe].Value;
				Rectangle frame = probe.Frame(1, Main.npcFrameCount[NPCID.Probe]);
				batch.Draw(probe, at - Main.screenPosition, frame, Color.White, Projectile.velocity.ToRotation() + MathHelper.Pi,
					frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
				MoonPixels.Disc(batch, at + Projectile.velocity * 16f, 2f + 6f * Charged, Alarm);
				MoonPixels.Line(batch, at, at + Projectile.velocity * (60f + 200f * Charged), Alarm * 0.4f);
				break;
		}
		return false;
	}
}
