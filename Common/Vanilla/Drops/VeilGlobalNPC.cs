using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;
using Wispbound.Content.NPCs;

namespace Wispbound.Common.Vanilla.Drops
{
	public class VeilGlobalNPC : GlobalNPC
	{
		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
			if (!SpiritVeilSystem.VeilActive || !player.ZoneOverworldHeight)
				return;

			spawnRate = System.Math.Max(1, spawnRate / 2);
			maxSpawns = (int)(maxSpawns * 1.5f);
		}

		public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
			if (!SpiritVeilSystem.VeilActive || !SpiritSpawn.InBigForest(spawnInfo))
				return;

			pool[ModContent.NPCType<SpiritFairy>()] = 0.55f;
			pool[ModContent.NPCType<SpiritCadejo>()] = 0.3f;
			int serpent = ModContent.NPCType<SpiritSerpentHead>();
			if (!NPC.AnyNPCs(serpent))
				pool[serpent] = 0.08f;
			pool[ModContent.NPCType<VeilWanderer>()] = 0.3f;
		}

		public override void ModifyGlobalLoot(GlobalLoot globalLoot) {
			globalLoot.Add(ItemDropRule.ByCondition(new VeilShardCondition(), ModContent.ItemType<VeilShard>(), 12));
		}
	}

	internal class VeilShardCondition : IItemDropRuleCondition
	{
		public bool CanDrop(DropAttemptInfo info) {
			return !info.IsInSimulation && SpiritVeilSystem.VeilActive
				&& !info.npc.friendly && info.npc.lifeMax > 5 && info.npc.value > 0;
		}

		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => Language.GetTextValue("Mods.Wispbound.Common.VeilDropCondition");
	}
}
