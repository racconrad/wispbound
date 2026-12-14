using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Weapons;

namespace Wispbound.Content.NPCs.Boss
{
	public partial class ElderWisp
	{
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			LeadingConditionRule classic = new LeadingConditionRule(new Conditions.NotExpert());
			classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<WispCore>(), 1, 12, 18));
			classic.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<MoonhoundBlade>(),
				ModContent.ItemType<WhisperBow>(), ModContent.ItemType<WispLanternStaff>()));
			classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<SpiritCharm>(), 3));
			classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 10, 16));
			npcLoot.Add(classic);
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<ElderWispBag>()));
		}

		public override void OnKill() {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedElderWisp, -1);
		}
	}
}
