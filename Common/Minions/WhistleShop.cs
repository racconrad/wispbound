using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Items.Summoning;

namespace Wispbound.Common.Minions;

public class WhistleShop : GlobalNPC
{
	public override void ModifyShop(NPCShop shop) {
		if (shop.NpcType != NPCID.BestiaryGirl) return;
		shop.Add(ModContent.ItemType<SignalWhistle>(),
			new Terraria.Condition(Language.GetText("Mods.Wispbound.Orders.ShopCondition"), () => WispboundWorldConfig.Now.MinionOrders));
	}
}
