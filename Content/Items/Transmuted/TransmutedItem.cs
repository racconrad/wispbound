using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Transmuted;

// An item of the lunar transmutations. Until its own art arrives it wears its origin's, tinted.
public abstract class TransmutedItem : ModItem
{
	protected virtual int Origin => ItemID.None;
	protected virtual Color Tint => Color.White;

	// A painted PNG named after the class wins over the borrowed vanilla sprite and its tint.
	private bool Painted => Origin == ItemID.None || ModContent.HasAsset(base.Texture);

	public override string Texture => Painted ? base.Texture : "Terraria/Images/Item_" + Origin;

	public override Color? GetAlpha(Color lightColor) => Painted ? null : lightColor.MultiplyRGB(Tint);

	// Starts from the origin's behaviour; each item then changes what makes it different.
	protected void Reshape(int origin, int damage, int rare = ItemRarityID.Pink) {
		Item.CloneDefaults(origin);
		Item.damage = damage;
		Item.rare = rare;
		Item.value = Item.sellPrice(gold: 5);
	}
}
