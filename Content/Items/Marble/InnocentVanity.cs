using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Marble;

[AutoloadEquip(EquipType.Head)]
public class LaurelHalo : ModItem
{
	public override void SetStaticDefaults() => ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = true;

	public override void SetDefaults() {
		Item.width = 60;
		Item.height = 40;
		Item.vanity = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 1);
	}
}

[AutoloadEquip(EquipType.Head)]
public class InnocentMask : ModItem
{
	public override void SetStaticDefaults() => ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;

	public override void SetDefaults() {
		Item.width = 40;
		Item.height = 36;
		Item.vanity = true;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 75);
	}
}
