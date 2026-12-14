using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Armor.Wispite
{
	// The full monk set: a glint in the hood, embers at the hands and a faint teal light.
	internal static class WispiteSetFx
	{
		private static readonly Color Teal = new(90, 235, 215);

		public static void Idle(Player player) {
			Lighting.AddLight(player.Center, Teal.ToVector3() * 0.25f);
			if (Main.rand.NextBool(12)) {
				Vector2 eyes = player.Center + new Vector2(6f * player.direction, -12f * player.gravDir);
				VfxArt.SpawnDust(eyes, player.velocity, DustID.TintableDustLighted, Teal, 0.8f);
			}
			if (Main.rand.NextBool(8)) {
				Vector2 hand = player.Center + new Vector2(Main.rand.NextFloat(-12f, 12f), 6f * player.gravDir);
				WispFlame.Emit(hand, player.velocity * 0.1f, Teal, 0.5f, 1, 2f);
			}
		}
	}
}
