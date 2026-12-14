using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Crystals
{
	// Rank I is crafted from biome materials, each next rank upgrades the one below with the materials of the next stage.
	public static class GearRecipes
	{
		private static readonly int[] Gems = { ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby };

		public static int Rarity(int rank) => rank switch { 1 => ItemRarityID.Green, 2 => ItemRarityID.Pink, _ => ItemRarityID.Yellow };

		public static void Register(GearItem gear) {
			GearRole role = gear.Role;
			Recipe r = gear.CreateRecipe();
			if (gear.Rank == 1) {
				r.AddIngredient(Gems[(int)gear.Id % Gems.Length], 2).AddIngredient<SpiritEssence>(6).AddTile(TileID.Anvils);
				if (role == GearRole.Form) r.AddIngredient<VeilShard>(5).AddIngredient(ItemID.FallenStar, 3);
				else r.AddIngredient<SporeGland>(10);
			}
			else {
				r.AddIngredient(ModContent.Find<ModItem>("Wispbound", gear.Id.ToString() + (gear.Rank - 1)).Type).AddTile(TileID.MythrilAnvil);
				if (gear.Rank == 3) r.AddIngredient<VoidEssence>(8).AddIngredient<WispCore>();
				else if (role == GearRole.Sigil) r.AddIngredient<StormShard>(8);
				else r.AddIngredient<PrismShard>(8);
			}
			r.Register();
		}
	}
}
