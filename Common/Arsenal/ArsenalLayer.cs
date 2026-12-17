using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Common.Arsenal;

// The weapon being drawn, reloaded or left to cool, seen by everyone.
public class ArsenalLayer : PlayerDrawLayer
{
	private static readonly Color Hot = new(255, 80, 50);

	public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead;

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Player player = drawInfo.drawPlayer;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = arms.Holding;
		if (kind == ArmKind.None || player.itemAnimation > 0) return;
		if (arms.Loading) ReloadPoses.Draw(ref drawInfo, kind, arms.ReloadShare);
		else if (arms.Drawn > 0) ChargePoses.Draw(ref drawInfo, arms.DrawShare);
		else if (arms.Cooling > 0) {
			// Held low and glowing while it cools.
			float shake = System.MathF.Sin(Main.GameUpdateCount * 0.9f) * 0.03f;
			PoseSprites.Add(ref drawInfo, PoseSprites.Item(player.HeldItem.type), new Vector2(12f, 6f), 0.5f + shake, 1f, Color.Lerp(Lighting.GetColor(player.Center.ToTileCoordinates()), Hot, 0.7f));
		}
	}
}
