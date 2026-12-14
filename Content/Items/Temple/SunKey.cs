using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Temple;

/// <summary>One of the two keys that lift the seal of the temple sanctum.</summary>
public class SunKey : ModItem
{
	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 44;
		Item.rare = ItemRarityID.Yellow;
	}
}
