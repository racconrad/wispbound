using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Items.Secrets;
using Wispbound.Content.Items.Weapons.Mire;
using Wispbound.Content.Items.Weapons.Ocean;

namespace Wispbound.Common.Secrets;

// Melee, ranged, magic and summon. The Shimmer turns each one into the next, so any class gets its own.
public class FallsWeapons : GlobalItem
{
	public static int[] All => [
		ModContent.ItemType<FallSong>(), ModContent.ItemType<TetheredHarpoon>(),
		ModContent.ItemType<FogPitcher>(), ModContent.ItemType<DrownedSailorBell>(),
	];

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => Array.IndexOf(All, entity.type) >= 0;

	public override void SetStaticDefaults() {
		int[] all = All;
		for (int i = 0; i < all.Length; i++) ItemID.Sets.ShimmerTransformToItem[all[i]] = all[(i + 1) % all.Length];
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) =>
		tooltips.Add(new TooltipLine(Mod, "FallsShimmer", Language.GetTextValue("Mods.Wispbound.Waterfall.Shimmer")));
}
