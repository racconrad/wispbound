using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Moon;

// The shimmer undoes the moon: the blessing comes off and a transmuted item turns back, keeping its reforge.
public class MoonRevert : ModSystem
{
	public override void Load() {
		On_Item.CanShimmer += (orig, item) => Touched(item) || orig(item);
		On_Item.GetShimmered += (orig, item) => {
			if (Touched(item)) Revert(item);
			else orig(item);
		};
	}

	private static bool Touched(Item item) => !item.IsAir
		&& (item.TryGetGlobalItem(out MoonBlessing moon) && moon.Kind != Blessing.None || MoonOrigin.Before(item) > ItemID.None);

	private static void Revert(Item item) {
		int before = MoonOrigin.Before(item), prefix = item.prefix;
		// A fresh item carries no blessing and no remembered origin.
		item.SetDefaults(before > ItemID.None ? before : item.type);
		if (prefix > 0) item.Prefix(prefix);

		// What the game does after any shimmer transformation.
		item.shimmered = true;
		item.shimmerTime = 1f;
		item.shimmerWet = item.wet = true;
		item.velocity *= 0.1f;
		if (Main.netMode == NetmodeID.SinglePlayer) {
			Item.ShimmerEffect(item.Center);
			return;
		}
		NetMessage.SendData(MessageID.ShimmerActions, -1, -1, null, 0, (int)item.Center.X, (int)item.Center.Y);
		NetMessage.SendData(MessageID.SyncItemsWithShimmer, -1, -1, null, item.whoAmI, 1f);
	}
}
