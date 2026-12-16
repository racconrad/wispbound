using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses
{
	// What every client reads from his motion: a fast fall leaves fading copies of the king and sheds gel, and the
	// landing is a heavy boom, a long quake, a wave of dirt along the ground and gel thrown high.
	public partial class KingSlimePatterns
	{
		private const int Trail = 7;
		private readonly Vector2[] trail = new Vector2[Trail];
		private float lastFall;

		public override void PostAI(NPC npc) {
			base.PostAI(npc);
			if (Main.dedServ || !WispboundWorldConfig.Now.BossAttacks) return;
			for (int i = Trail - 1; i > 0; i--) trail[i] = trail[i - 1];
			trail[0] = Math.Abs(npc.velocity.Y) > 9f ? npc.Center : Vector2.Zero;
			if (Math.Abs(npc.velocity.Y) > 9f && Main.rand.NextBool(2)) {
				Dust gel = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.4f, npc.height * 0.4f), DustID.t_Slime,
					-npc.velocity * 0.15f, 120, new Color(70, 130, 255, 120), Main.rand.NextFloat(1.2f, 1.8f));
				gel.noGravity = true;
			}
			if (lastFall > 18f && npc.velocity.Y == 0f) Splash(npc);
			lastFall = npc.velocity.Y;
		}

		public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			Texture2D texture = TextureAssets.Npc[npc.type].Value;
			Vector2 lift = new(0f, npc.frame.Height * npc.scale * 0.5f - npc.height * 0.5f - 4f);
			for (int i = Trail - 1; i >= 1; i--) {
				if (trail[i] == Vector2.Zero) continue;
				float fade = 1f - i / (float)Trail;
				spriteBatch.Draw(texture, trail[i] - lift - screenPos, npc.frame, drawColor * (0.45f * fade), npc.rotation,
					npc.frame.Size() * 0.5f, npc.scale, SpriteEffects.None, 0f);
			}
			return true;
		}

		private static void Splash(NPC npc) {
			Main.instance.CameraModifiers.Add(new PunchCameraModifier(npc.Center, Vector2.UnitY, 24f, 7f, 45, 2000f));
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f }, npc.Bottom);
			SoundEngine.PlaySound(SoundID.Item167 with { Pitch = -0.3f }, npc.Bottom);
			Wave(npc);
			for (int i = 0; i < 70; i++) {
				float x = Main.rand.NextFloat(-1f, 1f);
				Dust gel = Dust.NewDustPerfect(npc.Bottom + new Vector2(x * npc.width * 0.6f, -6f), DustID.t_Slime,
					new Vector2(x * Main.rand.NextFloat(5f, 14f), -Main.rand.NextFloat(2f, 11f)), 100, new Color(70, 130, 255, 120),
					Main.rand.NextFloat(1.6f, 2.8f));
				gel.noGravity = false;
			}
			for (int i = -5; i <= 5; i++)
				Gore.NewGore(npc.GetSource_FromAI(), npc.Bottom + new Vector2(i * npc.width * 0.14f - 16f, -28f),
					new Vector2(i * 0.9f, -Main.rand.NextFloat(0.5f, 2f)), Main.rand.Next(GoreID.Smoke1, GoreID.Smoke3 + 1), 1.4f);
		}

		// Dirt and stone kicked up from the floor itself, tallest next to the king and dying out with distance.
		private static void Wave(NPC npc) {
			const int Columns = 12;
			for (int i = 0; i < Columns; i++)
				for (int side = -1; side <= 1; side += 2) {
					Vector2 at = Ground(new Vector2(npc.Center.X + side * (npc.width * 0.5f + i * 34f), npc.Bottom.Y - 64f));
					float force = 1f - i / (float)Columns;
					for (int k = 0; k < 7; k++) {
						Dust debris = Dust.NewDustPerfect(at + new Vector2(Main.rand.NextFloat(-16f, 16f), -4f),
							k % 3 == 0 ? DustID.Stone : DustID.Dirt,
							new Vector2(side * Main.rand.NextFloat(1f, 4f), -Main.rand.NextFloat(3f, 11f) * force - 1f), 0, default,
							1.2f + force);
						debris.noGravity = false;
					}
					if (i % 2 == 0) Dust.NewDustPerfect(at - new Vector2(0f, 8f), DustID.Smoke, new Vector2(side * 3f * force, -1f), 120, default, 2.2f).noGravity = true;
				}
		}
	}
}
