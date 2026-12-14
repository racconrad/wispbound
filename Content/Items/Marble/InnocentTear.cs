using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

// Summons the Last Innocent in the marble caves once a mechanical boss has fallen. Its icon is one of her own shards.
public class InnocentTear : ModItem
{
	public override string Texture => LastInnocent.Art + "InnocentShard";

	public override void SetStaticDefaults() {
		Item.ResearchUnlockCount = 3;
		ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
		Main.RegisterItemAnimation(Type, new DrawAnimationVertical(8, 6));
	}

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 36;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Pink;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.consumable = true;
	}

	public override bool CanUseItem(Player player) =>
		NPC.downedMechBossAny && (player.ZoneMarble || Common.Systems.Cave.MarbleSanctum.Contains(player)) && !NPC.AnyNPCs(ModContent.NPCType<LastInnocent>());

	public override bool? UseItem(Player player) {
		if (player.whoAmI != Main.myPlayer) return true;
		int type = ModContent.NPCType<LastInnocent>();
		if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, type);
		else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
		return true;
	}

	public override void AddRecipes() =>
		CreateRecipe()
			.AddIngredient(ItemID.MarbleBlock, 30)
			.AddIngredient(ItemID.SoulofLight, 8)
			.AddIngredient(ItemID.PixieDust, 10)
			.AddTile(TileID.MythrilAnvil)
			.Register();
}
