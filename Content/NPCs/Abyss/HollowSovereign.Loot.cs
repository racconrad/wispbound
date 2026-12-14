using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Weapons;

namespace Wispbound.Content.NPCs.Abyss
{
	public partial class HollowSovereign
	{
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			LeadingConditionRule classic = new LeadingConditionRule(new Conditions.NotExpert());
			classic.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<VoidReaver>(), ModContent.ItemType<DeepSong>(),
				ModContent.ItemType<HollowCrownBow>(), ModContent.ItemType<GauntletScepter>()));
			classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<VoidHeart>(), 3));
			classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), 1, 16, 24));
			npcLoot.Add(classic);
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<HollowSovereignBag>()));
		}

		public override void OnKill() {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			// The rest of the armour comes apart with the chest.
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.ModNPC is SovereignPiece && (int)other.ai[0] == NPC.whoAmI) {
					other.life = 0;
					other.active = false;
					if (Main.netMode == NetmodeID.Server) {
						NetMessage.SendData(MessageID.SyncNPC, number: other.whoAmI);
					}
				}
			}
			if (DownedBossSystem.downedHollowSovereign) {
				return;
			}
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedHollowSovereign, -1);
			const string key = "Mods.Wispbound.Common.HollowSovereignDefeated";
			Color color = new Color(190, 120, 240);
			if (Main.netMode == NetmodeID.Server) {
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
				NetMessage.SendData(MessageID.WorldData);
			}
			else {
				Main.NewText(Language.GetTextValue(key), color);
			}
		}
	}
}
