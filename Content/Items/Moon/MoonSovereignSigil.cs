using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Content.Items.Transmuted;

namespace Wispbound.Content.Items.Moon;

// The Moon Lord's sigil: every released moon strikes, and the harmless ones bite.
public class MoonSovereignSigil : TransmutedItem
{
	protected override int Origin => ItemID.CelestialEmblem;
	protected override Color Tint => new(140, 255, 225);

	public override void SetDefaults() {
		Reshape(Origin, 0, ItemRarityID.Red);
		Item.value = Item.sellPrice(gold: 20);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<MoonPowers>().WearSigil();
}

public class MoonSovereignSigilDrop : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.MoonLordCore;

	// Expert worlds hand it out through the treasure bag instead.
	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
		LeadingConditionRule plain = new(new Conditions.NotExpert());
		plain.OnSuccess(ItemDropRule.Common(ModContent.ItemType<MoonSovereignSigil>()));
		npcLoot.Add(plain);
	}
}

public class MoonSovereignSigilBag : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.MoonLordBossBag;

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot) =>
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<MoonSovereignSigil>()));
}
