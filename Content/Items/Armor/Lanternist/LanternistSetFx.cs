using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Armor.Lanternist
{
	// Particles of the full set: a ghost flame on the hat, drifting motes, sparks at the heels and the pulse burst.
	internal static class LanternistSetFx
	{
		private static readonly Color Teal = new(120, 245, 240);
		private static readonly Color Violet = new(170, 120, 255);

		public static void Idle(Player player) {
			if (Main.rand.NextBool(4)) {
				Vector2 hat = player.Center + new Vector2(-6f * player.direction + Main.rand.NextFloat(-3f, 3f), -22f * player.gravDir);
				Mote(hat, new Vector2(player.velocity.X * 0.2f, -1f * player.gravDir), Teal, 1.1f);
			}
			if (Main.rand.NextBool(10)) {
				Vector2 around = player.Center + Main.rand.NextVector2Circular(22f, 30f);
				Mote(around, new Vector2(0f, -0.5f), Violet, 0.9f);
			}
			if (System.Math.Abs(player.velocity.X) > 2f && Main.rand.NextBool(2)) {
				Vector2 heel = player.Center + new Vector2(Main.rand.NextFloat(-8f, 8f), 18f * player.gravDir);
				Mote(heel, new Vector2(-player.velocity.X * 0.15f, -0.6f * player.gravDir), Teal, 1f);
			}
		}

		public static void Pulse(Vector2 center, float radius) {
			{
				// A circle of ghost-fire orbs rising off the edge of the blast.
				for (int i = 0; i < 18; i++) {
					Vector2 edge = (i * MathHelper.TwoPi / 18f).ToRotationVector2();
					WispFlame.Emit(center + edge * radius, edge * 1.2f, i % 3 == 0 ? Violet : Teal, 1.2f, 1, 4f);
				}
			}
			VfxArt.DustBurst(center, Teal, 30, 20f, 7f, 1.3f);
			VfxArt.DustBurst(center, Violet, 16, 12f, 4f, 1.1f, lift: 1f);
		}

		private static void Mote(Vector2 position, Vector2 velocity, Color color, float scale) =>
			VfxArt.SpawnDust(position, velocity, DustID.TintableDustLighted, color, scale);
	}
}
