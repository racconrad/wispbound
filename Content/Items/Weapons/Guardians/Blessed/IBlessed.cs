using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians.Blessed;

// Which burst of light a blessed weapon leaves where it strikes.
public enum BlessedStyle : byte { None, Petals, Ripples, Sunburst, Feathers, Cross, Helix, Sigil }

public interface IBlessed
{
	BlessedStyle Style { get; }
}

internal static class Blessing
{
	public static void Empower(Item item) {
		item.damage = (int)(item.damage * 1.5f);
		item.rare = ItemRarityID.Orange;
		item.value *= 2;
	}

	// Same tier as hellstone gear: the keeper waits at the gate of the Underworld.
	public static Recipe Recipe<TBase>(ModItem result) where TBase : ModItem =>
		result.CreateRecipe().AddIngredient<TBase>().AddIngredient<BlessedLight>(15).AddIngredient(ItemID.HellstoneBar, 8)
			.AddTile(TileID.Anvils);
}
