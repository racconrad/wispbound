using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Moon;

namespace Wispbound.Content.NPCs.Bosses;

public partial class UnfinishedTale
{
	// Every drop is rolled on its own, so a kill gives some of them and rarely all.
	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(new CommonDrop(ItemID.HealingPotion, 4, 5, 10, 3));
		npcLoot.Add(new CommonDrop(ItemID.Book, 5, 5, 10, 3));
		npcLoot.Add(ItemDropRule.Common(ItemID.GoldBar, 2, 8, 12));
		npcLoot.Add(new CommonDrop(ItemID.FallenStar, 5, 8, 12, 2));
		// The bookmark follows the world's evil.
		npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsCorruption(), ModContent.ItemType<RottenBookmark>(), 10, 1, 1, 3));
		npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsCrimson(), ModContent.ItemType<BleedingBookmark>(), 10, 1, 1, 3));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OracleBookKey>(), 8));
	}
}
