using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents;

// A crafted way to call the events that vanilla leaves to luck or to a rare drop.
public abstract class EventSummon : ModItem
{
	private protected abstract EventRequest Request { get; }

	public override void SetDefaults() {
		Item.width = Item.height = 28;
		Item.maxStack = Item.CommonMaxStack;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 45;
		Item.consumable = true;
		Item.rare = ItemRarityID.Green;
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		SoundEngine.PlaySound(SoundID.Roar, player.position);
		EventRequests.Send(Request);
		return true;
	}
}

public class StormGel : EventSummon
{
	private protected override EventRequest Request => EventRequest.SlimeRain;

	public override bool CanUseItem(Player player) => !Main.slimeRain && !Main.raining;

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Gel, 50).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.WorkBenches).Register();
}

public class MartianBeacon : EventSummon
{
	private protected override EventRequest Request => EventRequest.Martians;

	public override bool CanUseItem(Player player) => NPC.downedGolemBoss && Main.invasionType == 0;

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.Ectoplasm, 5).AddIngredient(ItemID.Wire, 20)
		.AddTile(TileID.MythrilAnvil).AddCondition(Condition.DownedGolem).Register();
}

// Pirates already have their map; it only needed a recipe.
public class PirateMapRecipe : ModSystem
{
	public override void AddRecipes() => Recipe.Create(ItemID.PirateMap)
		.AddIngredient(ItemID.Silk, 10).AddIngredient(ItemID.GoldBar, 5).AddIngredient(ItemID.SoulofLight, 3)
		.AddTile(TileID.Anvils).AddCondition(Condition.Hardmode).Register();
}
