using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Fae.Unseelie;

public abstract class UnseelieAccessoryBase : ModItem
{
	protected abstract int Rarity { get; }
	protected abstract int ValueSilver { get; }

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

	public override void SetDefaults() {
		Item.DefaultToAccessory(28, 28);
		Item.rare = Rarity;
		Item.value = Item.sellPrice(silver: ValueSilver);
	}
}

public class HexedThimble : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Blue;
	protected override int ValueSilver => 80;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().hexedThimble = true;
}

public class SanguineLocket : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Blue;
	protected override int ValueSilver => 80;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().sanguineLocket = true;
}

public class CinderRibbon : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Orange;
	protected override int ValueSilver => 150;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().cinderRibbon = true;
}

public class ShroudVeil : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Orange;
	protected override int ValueSilver => 150;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().shroudVeil = true;
}

public class HushBell : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Orange;
	protected override int ValueSilver => 180;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().hushBell = true;
}

public class MarshLanternCharm : UnseelieAccessoryBase
{
	protected override int Rarity => ItemRarityID.Green;
	protected override int ValueSilver => 110;

	public override void UpdateAccessory(Player player, bool hideVisual) =>
		player.GetModPlayer<UnseelieAccessoryPlayer>().marshLanternCharm = true;
}
