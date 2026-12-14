using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	// The howling skull: it flies wrapped in lantern fire and bends toward the player; close in, its jaw gapes,
	// it howls and bursts into three flames. The fire is code; the jaw is its own sprite, swung open by code.
	public class LanternSkull : ModProjectile
	{
		private const float HowlRange = 150f;
		private static readonly Color Teal = BossColors.ElderTeal, Violet = BossColors.ElderViolet;

		private ref float Howl => ref Projectile.ai[0];
		// 0 plain burst, 1 residual flames, 2 fire zone, 3 spectral trail
		private int Variant => (int)Projectile.ai[1];
		private static readonly Color[] EyeColors = { Color.White, BossColors.ElderTeal, new(255, 150, 90), new(140, 255, 190) };

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 26;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 220;
		}

		public override void AI() {
			Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
			if (Howl == 0f) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 7.5f, 0.025f);
				if (Projectile.DistanceSQ(target.Center) < HowlRange * HowlRange) {
					Howl = 1f;
					SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = 0.4f, Volume = 0.7f }, Projectile.Center);
				}
			}
			else if (++Howl > 22f) {
				Projectile.Kill();
				return;
			}
			else {
				Projectile.velocity *= 0.9f;
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.8f, 0.8f);
			if (Variant == 3 && Howl == 0f && Main.netMode != NetmodeID.MultiplayerClient && ++Projectile.localAI[1] % 24 == 0)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<LanternFlame>(), Projectile.damage / 2, 0f, Main.myPlayer, 0f, 0f, 1f);
			Flames();
		}

		// Hell-fire in sparks: embers fly off and rise, a ribbon of cold fire trails behind, smoke drifts away.
		private void Flames() {
			if (Main.dedServ || !VfxArt.Visible(Projectile.Center, 120f)) return;
			Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitX);
			bool howling = Howl > 0f;
			bool second = NPCs.Boss.ElderFx.SecondPhase();
			NPCs.Boss.ElderFx.Trail(Projectile.Center, Projectile.velocity, second, howling ? 4 : 2);
			NPCs.Boss.ElderFx.Glow(Projectile.Center, second, howling ? 1.8f : 1f);
			for (int i = 0; i < (howling ? 4 : 2); i++) {
				Color c = Main.rand.NextBool(3) ? Violet : Teal;
				new SparkParticle(Projectile.Center + back * 6f + Main.rand.NextVector2Circular(9f, 9f),
					back * Main.rand.NextFloat(1.5f, 4.5f) + Main.rand.NextVector2Circular(1.2f, 1.2f), c, Main.rand.NextFloat(0.7f, 1.1f), 26, 0.95f, -0.05f).Emit();
			}
			new GlowParticle(Projectile.Center + back * 10f + Main.rand.NextVector2Circular(6f, 6f), back * 1.2f, Teal, Main.rand.NextFloat(0.5f, 0.8f), 18).Emit();
			if (Main.GameUpdateCount % 5 == 0)
				new RibbonParticle(Projectile.Center, back * 2f, Main.rand.NextBool() ? Teal : Violet, 7f, 28, Main.rand.NextFloat(-0.08f, 0.08f)).Emit();
			if (Main.rand.NextBool(3))
				new SmokeParticle(Projectile.Center + back * 14f, back * 0.6f + new Vector2(0f, -0.4f), new Color(14, 26, 30) * NPCs.Boss.ElderFx.Shade, 0.5f, 1.4f, 34).Emit();
			// before it howls, sparks are pulled into its mouth
			if (howling) {
				Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(30f, 60f);
				new RoundGlowParticle(from, (Projectile.Center - from) / 8f, Color.White, 0.5f, 8, 1f).Emit();
			}
		}

		public override void OnKill(int timeLeft) {
			if (Main.netMode != NetmodeID.MultiplayerClient && Howl > 0f) {
				int flame = ModContent.ProjectileType<LanternFlame>();
				if (Variant == 1)
					for (int i = -1; i <= 1; i++)
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
							Projectile.velocity.SafeNormalize(Vector2.UnitY).RotatedBy(i * 0.5f) * 6f, flame, Projectile.damage * 2 / 3, 0f, Main.myPlayer, 1f);
				else if (Variant == 2)
					// a ring of falling fire that settles into a short-lived patch around the burst
					for (int i = 0; i < 5; i++)
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
							new Vector2((i - 2) * 1.6f, -2f), flame, Projectile.damage / 2, 0f, Main.myPlayer, 1f);
			}
			if (Main.dedServ) return;
			bool second = NPCs.Boss.ElderFx.SecondPhase();
			for (int i = 0; i < 10; i++)
				WispFlame.Emit(Projectile.Center, Main.rand.NextVector2CircularEdge(3f, 3f), second ? Violet : Teal, 1.3f, 1, 6f);
			NPCs.Boss.ElderFx.Blast(Projectile.Center, second, Howl > 0f ? 1.5f : 0.9f);
			new RingParticle(Projectile.Center, Teal, 6f, 90f, 20).Emit();
			new RingParticle(Projectile.Center, Violet, 4f, 56f, 16).Emit();
			new RoundGlowParticle(Projectile.Center, Vector2.Zero, Color.White, 2.2f, 10).Emit();
			for (int i = 0; i < 22; i++)
				new SparkParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 10f),
					Main.rand.NextBool() ? Teal : Violet, 1.1f, 26, 0.94f, -0.04f).Emit();
			for (int i = 0; i < 4; i++)
				new SmokeParticle(Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), new Color(14, 26, 30) * NPCs.Boss.ElderFx.Shade, 0.7f, 2f, 40).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 at = Projectile.Center - Main.screenPosition;
			float t = (float)Main.GameUpdateCount * 0.25f + Projectile.whoAmI;
			// a pulsing glow behind it; the sparks around it do the burning
			float howl = Howl > 0f ? MathF.Min(1f, Howl / 6f) : 0f;
			float pulse = 1f + 0.12f * MathF.Sin(t * 1.3f);
			VfxTextures.Bloom(Main.spriteBatch, at, Teal, (50f + 40f * howl) * pulse, 0.55f);
			VfxTextures.Bloom(Main.spriteBatch, at, Violet, 30f * pulse, 0.4f);
			// the skull bobs, its jaw swinging wide when it howls
			Texture2D skull = TextureAssets.Projectile[Type].Value;
			Texture2D jaw = ModContent.Request<Texture2D>("Wispbound/Content/Projectiles/Boss/LanternSkullJaw").Value;
			SpriteEffects flip = Projectile.velocity.X < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			float tilt = MathF.Sin(t * 0.6f) * 0.12f;
			float open = Howl > 0f ? MathF.Min(1f, Howl / 6f) : (MathF.Sin(t * 0.8f) * 0.5f + 0.5f) * 0.25f;
			Vector2 head = at - new Vector2(0f, 5f); // the jaw hangs below, so the head sits a little high
			Vector2 hinge = head + new Vector2(0f, skull.Height * 0.5f - 2f).RotatedBy(tilt);
			Main.EntitySpriteDraw(jaw, hinge + new Vector2(0f, 10f * open), null, Color.White, tilt + open * 0.3f * (flip == 0 ? 1 : -1),
				new Vector2(jaw.Width * 0.5f, 0f), 1f, flip);
			Main.EntitySpriteDraw(skull, head, null, Color.White, tilt, skull.Size() * 0.5f, 1f, flip);
			// cold fire burns in the sockets and flares wide when it howls
			for (int side = -1; side <= 1; side += 2) {
				Vector2 eye = head + new Vector2(side * 10f, 2f).RotatedBy(tilt);
				VfxTextures.Bloom(Main.spriteBatch, eye, EyeColors[Variant % EyeColors.Length], 8f + 6f * howl, 0.9f);
				VfxTextures.Bloom(Main.spriteBatch, eye, Teal, 14f + 14f * howl, 0.7f);
			}
			if (howl > 0f) VfxArt.Flare(Main.spriteBatch, at, Teal, 0f, new Vector2(120f * howl, 14f), 0.7f);
			return false;
		}
	}
}
