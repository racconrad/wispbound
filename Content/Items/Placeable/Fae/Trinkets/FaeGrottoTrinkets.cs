using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Fae;

namespace Wispbound.Content.Items.Placeable.Fae.Trinkets
{
	public class ChimeShard : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(24, 28);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1, silver: 20));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FaeGrottoPlayer>().ChimeShard = true;
	}

	public class CapglowCharm : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(24, 28);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1, silver: 20));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FaeGrottoPlayer>().CapglowCharm = true;
	}

	public class MoonmossLocket : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(24, 28);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1, silver: 20));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FaeGrottoPlayer>().MoonmossLocket = true;
	}

	public class AmberAmulet : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(24, 28);
			Item.defense = 3;
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1, silver: 20));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FaeGrottoPlayer>().AmberAmulet = true;
	}

	public class BlightWard : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(26, 26);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1, silver: 20));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) =>
			player.GetModPlayer<FaeGrottoPlayer>().BlightWard = true;
	}
}
