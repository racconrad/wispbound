using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Minions;

namespace Wispbound.Content.Items.Summoning;

public class SignalWhistle : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 24;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.UseSound = SoundID.Item128;
		Item.noMelee = true;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.buyPrice(gold: 5);
	}

	// Right click picks the command, left click gives it.
	public override bool AltFunctionUse(Player player) => true;

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		CommandPlayer orders = player.GetModPlayer<CommandPlayer>();
		if (player.altFunctionUse == 2) orders.Cycle();
		else orders.Perform();
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips) {
		Command chosen = Main.LocalPlayer.GetModPlayer<CommandPlayer>().Chosen;
		tooltips.Add(new TooltipLine(Mod, "Command", Language.GetTextValue("Mods.Wispbound.Orders.Chosen",
			Language.GetTextValue("Mods.Wispbound.Orders." + chosen), CommandPlayer.Bound)));
	}
}
