using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Common.Resonance.Runes
{
	// Two layers share the ring: runes behind the wearer go under the body, runes in front go over it.
	public abstract class RuneLayer : PlayerDrawLayer
	{
		private static readonly Rune[] Buffer = new Rune[4];
		protected abstract bool Front { get; }

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => !Main.gameMenu && drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead
			&& !drawInfo.drawPlayer.invis && !RunePlayer.HiddenByViewer;

		protected override void Draw(ref PlayerDrawSet drawInfo) {
			Player player = drawInfo.drawPlayer;
			int count = RuneOrbit.Collect(player, Buffer);
			for (int i = 0; i < count; i++) {
				Vector2 at = RuneOrbit.Position(player, i, count, out float depth, out float spin);
				if ((depth >= 0f) == Front) RuneOrbit.Draw(ref drawInfo, Buffer[i], at, depth, spin);
			}
		}
	}

	public class RuneLayerBack : RuneLayer
	{
		protected override bool Front => false;
		public override Position GetDefaultPosition() => PlayerDrawLayers.BeforeFirstVanillaLayer;
	}

	public class RuneLayerFront : RuneLayer
	{
		protected override bool Front => true;
		public override Position GetDefaultPosition() => PlayerDrawLayers.AfterLastVanillaLayer;
	}
}
