using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance
{
	// The eight resonance accessories are cores: one build-defining effect at a time.
	public class CoreRule : GlobalItem
	{
		private static readonly HashSet<string> Cores = new() {
			"VoidFocus", "SpiritCharm", "FaeSlippers", "ResonancePrism", "ChaosDice", "EchoCore", "VoidHeart", "PrismaticCatalyst",
		};

		public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
			lateInstantiation && entity.ModItem?.Mod is Wispbound && Cores.Contains(entity.ModItem.Name);

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			equippedItem.ModItem?.Mod is not Wispbound || !Cores.Contains(equippedItem.ModItem.Name) || equippedItem.type == incomingItem.type;

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) =>
			tooltips.Add(new TooltipLine(Mod, "ResonanceCore", Language.GetTextValue("Mods.Wispbound.Crystals.Core")) { OverrideColor = Color.Gold });
	}
}
