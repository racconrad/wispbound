using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

// Hardmode guardians that only show up under their own condition: tougher, and they always drop their core and
// their accessory.
public abstract class SpecialGuardian : GuardianBase
{
	protected abstract int AccessoryType { get; }
	protected abstract bool Condition(NPCSpawnInfo info);

	protected sealed override bool InHome(NPCSpawnInfo info) => Main.hardMode && Condition(info);

	// Their core is the prize of the fight, never a gift for helping them.
	protected override bool Gifts => false;

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.lifeMax = 4200;
		NPC.defense = 28;
		NPC.rarity = 4;
		NPC.value = Item.buyPrice(gold: 5);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(EssenceType));
		npcLoot.Add(ItemDropRule.Common(AccessoryType));
	}
}
