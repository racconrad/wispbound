using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Common.Arsenal;

// The weapon being charged or reloaded, seen by everyone.
public class ArsenalLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead;

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Player player = drawInfo.drawPlayer;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = arms.Holding;
		if (kind == ArmKind.None || player.itemAnimation > 0) return;
		if (arms.Loading) ReloadPoses.Draw(ref drawInfo, kind, arms.ReloadShare);
		else if (arms.Drawn > 0) ChargePoses.Draw(ref drawInfo, kind, arms.Drawn);
	}
}
