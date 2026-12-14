using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Items.Tools.Wispite
{
	// The spirit trapped in the metal: the tools light the way while held and shed embers on the swing.
	internal static class WispiteToolFx
	{
		private static readonly Color Teal = new(90, 235, 215);

		public static void Hold(Player player) => Lighting.AddLight(player.Center, Teal.ToVector3() * 0.6f);

		public static void Swing(Rectangle hitbox) {
			if (Main.rand.NextBool(6)) WispFlame.Emit(Main.rand.NextVector2FromRectangle(hitbox), Vector2.Zero, Teal, 0.5f, 1, 2f);
		}
	}
}
