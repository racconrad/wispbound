using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Items.Sky
{
	[AutoloadEquip(EquipType.Wings)]
	public class IriyWings : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
			// Early-Hardmode wings: 150 ticks of flight, faster than the old pre-Hardmode band.
			ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(150, 6.6f, 1.2f);
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 30;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 2, silver: 50);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<IriyPlayer>().IriyWings = true;
		}

		public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
			ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend) {
			ascentWhenFalling = 0.75f;
			ascentWhenRising = 0.14f;
			maxCanAscendMultiplier = 1f;
			maxAscentMultiplier = 2.0f;
			constantAscend = 0.125f;
		}
	}
}
