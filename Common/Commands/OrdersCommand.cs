using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Minions;
using Wispbound.Content.Items.Summoning;

namespace Wispbound.Common.Commands;

// /orders give: every summon staff with an order. /orders: what orders added since last asked.
public class OrdersCommand : DevCommand
{
	public override string Command => "orders";
	public override string Usage => "/orders [give]";
	public override string Description => Text("OrdersDescription");

	protected override void Run(CommandCaller caller, string[] args) {
		if (args.Length > 0 && args[0] == "give") {
			for (int type = 1; type < ItemLoader.ItemCount; type++)
				if (type == ItemID.StormTigerStaff || type == ModContent.ItemType<SignalWhistle>() || OrderTricks.Table.ContainsKey(ContentSamples.ItemsByType[type].shoot))
					caller.Player.QuickSpawnItem(caller.Player.GetSource_FromThis(), type);
			return;
		}
		caller.Reply(Text("OrdersReport", OrderMeter.Orders, OrderMeter.Total, OrderRules.Share(OrderMeter.Orders, OrderMeter.Total)));
		OrderMeter.Orders = OrderMeter.Total = 0;
	}
}
