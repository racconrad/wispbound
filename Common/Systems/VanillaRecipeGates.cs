using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.Items.Sky;
using Wispbound.Content.Items.Fae.Unseelie;
using Wispbound.Common.Config;

namespace Wispbound.Common.Systems;

/// <summary>Adds a mod material to vanilla weapons and summons so they are not reached too early.</summary>
public class VanillaRecipeGates : ModSystem
{
	public override void PostAddRecipes() {
		if (!WispboundWorldConfig.Now.RecipeGates) return;
		for (int i = 0; i < Recipe.numRecipes; i++) {
			Recipe recipe = Main.recipe[i];
			if (recipe.Mod != null)
				continue;
			switch (recipe.createItem.type) {
				case ItemID.SuspiciousLookingEye: recipe.AddIngredient<PrismShard>(2); break;
				case ItemID.WormFood or ItemID.BloodySpine: recipe.AddIngredient<SporeGland>(4); break;
				case ItemID.Abeemination: recipe.AddIngredient<SporeGland>(5); break;
				case ItemID.MechanicalEye or ItemID.MechanicalWorm or ItemID.MechanicalSkull: recipe.AddIngredient<SpiritEssence>(6); break;
				case ItemID.ThornChakram: recipe.AddIngredient<SporeGland>(4); break;
				case ItemID.BluePhaseblade or ItemID.RedPhaseblade or ItemID.GreenPhaseblade or ItemID.PurplePhaseblade
					or ItemID.WhitePhaseblade or ItemID.YellowPhaseblade or ItemID.OrangePhaseblade:
					recipe.AddIngredient<PrismShard>(4); break;
				case ItemID.MoltenFury: recipe.AddIngredient<VeilShard>(4); break;
				case ItemID.Megashark: recipe.AddIngredient<SpiritEssence>(8); break;
				case ItemID.BladeofGrass: recipe.AddIngredient<SporeGland>(6); break;
				case ItemID.DiamondStaff: recipe.AddIngredient<PrismShard>(4); break;
				case ItemID.ManaRegenerationBand: recipe.AddIngredient<SpiritEssence>(6); break;
				case ItemID.NightsEdge: recipe.AddIngredient<SpiritEssence>(10).AddIngredient<VeilShard>(6); break;
				case ItemID.DemonWings or ItemID.AngelWings: recipe.AddIngredient<StormShard>(8); break;
				case ItemID.CrystalStorm: recipe.AddIngredient<PrismShard>(8); break;
				case ItemID.RainbowRod: recipe.AddIngredient<FaeDust>(10); break;
				case ItemID.MagicalHarp: recipe.AddIngredient<ChoralPlume>(8); break;
				case ItemID.TrueExcalibur: recipe.AddIngredient<BlessedLight>(8); break;
				// Post-Plantera growth waits on the Mire Prism's sap.
				case ItemID.TerraBlade: recipe.AddIngredient<MireSap>(10); break;
				case ItemID.ShroomiteHeadgear or ItemID.ShroomiteMask or ItemID.ShroomiteHelmet or ItemID.ShroomiteBreastplate
					or ItemID.ShroomiteLeggings: recipe.AddIngredient<MireSap>(6); break;
				case ItemID.FireGauntlet: recipe.AddIngredient<MireSap>(8); break;
				case ItemID.DestroyerEmblem or ItemID.PapyrusScarab: recipe.AddIngredient<MireSap>(10); break;
				case ItemID.CelestialShell: recipe.AddIngredient<MireSap>(12); break;
			}
		}
	}
}
