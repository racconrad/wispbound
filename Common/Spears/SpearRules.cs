using Terraria;
using Terraria.ID;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Spears;

// The game also counts the Old One's Army staves as spears; those are left alone.
internal static class SpearRules
{
	public static bool Is(Item item) => item.ModItem == null && ItemID.Sets.Spears[item.type]
		&& !ArsenalRules.OldOnesArmy(item);

	public static bool Live(Item item) => WispboundWorldConfig.Now.Spears && Is(item);
}
