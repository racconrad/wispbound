using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Temple;

/// <summary>One of the two keys that lift the seal of the temple sanctum.</summary>
public class MoonKey : ModItem
{
	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 40;
		Item.rare = ItemRarityID.Yellow;
	}
}
