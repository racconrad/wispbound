using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.NPCs.Jungle.Prism;

namespace Wispbound.Content.Items.Prism;

// Stand-in art: the game's own sprite for the item named in Look, until the real drawing exists.
public abstract class PlaceholderItem : ModItem
{
	protected abstract int Look { get; }
	public override string Texture => "Terraria/Images/Item_" + Look;
}

public class MireSap : PlaceholderItem
{
	protected override int Look => ItemID.Vine;

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

	public override void SetDefaults() {
		Item.width = Item.height = 24;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Lime;
		Item.value = Item.sellPrice(silver: 60);
	}
}

public class MireSeed : BossSummon
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.LifeFruit;
	protected override int Boss => ModContent.NPCType<MirePrism>();
	protected override bool Allowed(Player player) => player.ZoneJungle && NPC.downedPlantBoss;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.rare = ItemRarityID.Lime;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient<PrismShard>(10)
		.AddIngredient<SpiritEssence>(12).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.MythrilAnvil).Register();
}

public class MireBag : PlaceholderItem
{
	protected override int Look => ItemID.PlanteraBossBag;

	public override void SetStaticDefaults() {
		ItemID.Sets.BossBag[Type] = true;
		Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.rare = ItemRarityID.Expert;
		Item.expert = true;
	}

	public override bool CanRightClick() => true;

	public override void ModifyItemLoot(ItemLoot itemLoot) {
		itemLoot.Add(ItemDropRule.OneFromOptions(1, PrismLoot.Weapons()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<VerdantHeart>()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<MireSap>(), 1, 25, 35));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootHook>(), 3));
		itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<MirePrism>()));
	}
}

public static class PrismLoot
{
	public static int[] Weapons() => [ModContent.ItemType<SapBlade>(), ModContent.ItemType<VineBow>(),
		ModContent.ItemType<SporeTome>(), ModContent.ItemType<SproutStaff>()];
}
