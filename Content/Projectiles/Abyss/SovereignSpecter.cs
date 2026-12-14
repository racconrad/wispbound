using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// A ghost shaken loose from a broken pauldron: it drifts up and wavers, then picks its target and swoops.
	// ai[0] is how many ticks it drifts before it swoops.
	public class SovereignSpecter : SovereignAttackProjectile
	{
		private const int Trail = 16;
		private const float TopSpeed = 9.5f;
		protected override int Life => 280;
		private int Drift => (int)Projectile.ai[0];

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ProjectileID.Sets.TrailCacheLength[Type] = Trail;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 26;
		}

		protected override void Behave() {
			if (Age < Drift) {
				Projectile.velocity = new Vector2(MathF.Sin(Age * 0.11f + Projectile.whoAmI) * 1.3f, -0.8f);
			}
			else if (Main.netMode != NetmodeID.MultiplayerClient) {
				Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
				if (Age == Drift) {
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 2f;
					Projectile.netUpdate = true;
				}
				// A faint pull toward the player while it swoops, so the dive can be read and sidestepped.
				Vector2 toward = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
				Vector2 heading = Projectile.velocity.SafeNormalize(toward);
				float speed = Math.Min(Projectile.velocity.Length() * 1.035f + 0.1f, TopSpeed);
				Projectile.velocity = Vector2.Lerp(heading, toward, 0.02f).SafeNormalize(heading) * speed;
			}
			if (Main.dedServ)
				return;
			Lighting.AddLight(Projectile.Center, 0.12f, 0.4f, 0.5f);
			if (Age % 3 == 0)
				SovereignFx.Wisp(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f));
		}

		// A ghost: a hooded head with two hollow eyes and a ribbon tail of its own past positions, thin at the end
		// and fanning out toward the head, deep blue fading to pale. It is born in a turning star and pulses as it floats.
		public override bool PreDraw(ref Color lightColor) {
			Vector2[] path = new Vector2[Trail];
			int points = 0;
			for (int i = 0; i < Trail; i++) {
				if (Projectile.oldPos[i] == Vector2.Zero)
					break;
				path[points++] = Projectile.oldPos[i] + Projectile.Size * 0.5f;
			}
			Vector2 center = Projectile.Center;
			float fade = Math.Min(1f, Age / 16f) * Math.Min(1f, (Life - Age) / 14f);
			float pulse = 1f + 0.07f * MathF.Sin(Age * 0.3f + Projectile.whoAmI);
			float flicker = 0.8f + 0.2f * MathF.Sin(Age * 0.5f + Projectile.whoAmI);
			int age = Age;
			PixelLayer.Submit((batch, screen) => {
				Texture2D pixel = TextureAssets.MagicPixel.Value;
				Rectangle one = new(0, 0, 1, 1);
				for (int i = points - 1; i > 0; i--) {
					float k = 1f - i / (float)points;
					Vector2 from = path[i], to = path[i - 1];
					Vector2 delta = to - from;
					Color color = Color.Lerp(new Color(40, 150, 215), new Color(130, 225, 245), k) * (k * fade);
					batch.Draw(pixel, (from + to) * 0.5f - screen, one, new Color(color.R, color.G, color.B, 0) * 0.85f, delta.ToRotation(),
						new Vector2(0.5f), new Vector2(delta.Length() + 2f, 3f + 17f * k * pulse), SpriteEffects.None, 0f);
				}
				Vector2 head = center - screen;
				float size = 21f * pulse;
				batch.Draw(pixel, head, one, new Color(60, 190, 235, 0) * (0.3f * fade), MathHelper.PiOver4, new Vector2(0.5f), new Vector2(size + 12f), SpriteEffects.None, 0f);
				batch.Draw(pixel, head, one, new Color(130, 225, 245) * (0.85f * fade * flicker), MathHelper.PiOver4, new Vector2(0.5f), new Vector2(size), SpriteEffects.None, 0f);
				batch.Draw(pixel, head, one, new Color(225, 250, 255, 0) * (0.8f * fade), MathHelper.PiOver4, new Vector2(0.5f), new Vector2(size * 0.52f), SpriteEffects.None, 0f);
				foreach (float side in new[] { -4f, 4f })
					batch.Draw(pixel, head + new Vector2(side, -1f), one, new Color(20, 70, 110) * fade, 0f, new Vector2(0.5f), new Vector2(3f, 5f), SpriteEffects.None, 0f);
				if (age < 16)
					SovereignFx.Star(batch, head, age * 0.3f, 46f * (1f - age / 16f), SovereignFx.Pale);
			});
			return false;
		}

		// It does not simply vanish: the points of its tail burst into dust and wisps, and a ring of chips flies out.
		public override void OnKill(int timeLeft) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < Trail; i += 3) {
				if (Projectile.oldPos[i] == Vector2.Zero)
					continue;
				Vector2 at = Projectile.oldPos[i] + Projectile.Size * 0.5f;
				SovereignFx.Wisp(at);
				new ShardParticle(at, Main.rand.NextVector2Circular(2.5f, 2.5f), SovereignFx.Pale, 0.5f, 22).Emit();
			}
			for (int i = 0; i < 6; i++)
				new ShardParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1f, 3.5f), i % 2 == 0 ? SovereignFx.Pale : SovereignFx.Cyan, 0.7f, 24).Emit();
		}
	}
}
