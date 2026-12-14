using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public abstract class ElementalTonic : ModItem
	{
		protected abstract int BuffType { get; }

		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = Item.useTime = 17;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.consumable = true;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 20);
			Item.buffType = BuffType;
			Item.buffTime = 6 * 60 * 60;
		}

		public override bool CanUseItem(Player player) =>
			player.GetModPlayer<TonicUsePlayer>().LastUseTick != Main.GameUpdateCount;

		public override bool? UseItem(Player player) {
			// Quick Buff otherwise drinks every distinct tonic in the same inventory pass.
			player.GetModPlayer<TonicUsePlayer>().LastUseTick = Main.GameUpdateCount;
			for (int i = player.CountBuffs() - 1; i >= 0; i--) {
				int activeType = player.buffType[i];
				if (BuffType == activeType) continue;
				if (BuffLoader.GetBuff(activeType) is ElementalTonicBuff)
					player.ClearBuff(activeType);
			}
			return null;
		}

		protected Recipe TonicRecipe<TMaterial>(int ingredient, int herb) where TMaterial : ModItem =>
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient<TMaterial>()
				.AddIngredient(ingredient).AddIngredient(herb).AddTile(TileID.Bottles);
	}
}
