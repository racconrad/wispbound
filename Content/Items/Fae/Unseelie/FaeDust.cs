using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Fae.Unseelie;

public class FaeDust : ModItem
{
	// Rank I gear that can be rerolled into another one.
	private static readonly string[] GearNames = {
		"HauntForm1", "SporeForm1", "ShardForm1", "StaticForm1", "VoidForm1",
		"VanguardLens1", "MarksmanLens1", "ArcanistLens1", "ShepherdLens1",
	};

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 24;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 2);
	}

	public override void AddRecipes() {
		List<int> gear = new();
		foreach (string name in GearNames) {
			if (ModContent.TryFind("Wispbound", name, out ModItem frag))
				gear.Add(frag.Type);
		}
		if (gear.Count < 2)
			return;

		Condition randomLabel = new(Language.GetText("Mods.Wispbound.Conditions.RandomGear"), () => true);

		for (int i = 0; i < gear.Count; i++) {
			int index = i;
			int inputType = gear[index];
			int placeholderOut = gear[(index + 1) % gear.Count];
			Recipe.Create(placeholderOut)
				.AddIngredient(inputType, 1)
				.AddIngredient(Type, 10)
				.AddTile(TileID.WorkBenches)
				.AddCondition(randomLabel)
				.AddOnCraftCallback((_, item, _, _) => {
					int pick = Main.rand.Next(gear.Count - 1);
					int chosen = gear[pick >= index ? pick + 1 : pick];
					item.SetDefaults(chosen);
				})
				.Register();
		}
	}
}
