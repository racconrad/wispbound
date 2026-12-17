using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Wispbound.Content.Items.Keepers;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// The Chained Custodian: a giant spirit tied to the seal under the dungeon. Chained it cannot move; each chain that
// snaps frees more of it. It follows a fixed script per phase (see ChainedCustodian.Script.cs).
public partial class ChainedCustodian : KeeperBoss
{
	protected override int Frames => 32;
	protected override int Life => 48000;
	protected override int Armor => 32;
	protected override int Contact => 80;
	protected override float[] Turns => [0.7f, 0.35f];
	protected override bool Still => Phase == 0 || Action == Act.Leap;
	// The script paces the fight; the base timer never fires an attack.
	protected override int Gap(int phase) => int.MaxValue;
	protected override void Attack() { }

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.width = 110;
		NPC.height = 130;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) =>
		Action != Act.Death && base.CanHitPlayer(target, ref cooldownSlot);

	// The killing blow starts the collapse instead; the server ends it with a real kill so loot drops once.
	public override bool CheckDead() {
		if (Action == Act.Death) return Timer >= DeathTicks;
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		if (Main.netMode != NetmodeID.MultiplayerClient) Begin(Act.Death);
		return false;
	}

	private List<CustodianAnchor> Anchors() {
		List<CustodianAnchor> found = [];
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.ModNPC is CustodianAnchor anchor && (int)npc.ai[0] == NPC.whoAmI) found.Add(anchor);
		return found;
	}

	// The anchors let go once the chains snap, and when the Custodian falls.
	internal bool Freed => Phase > 0 || Scene || Action == Act.Death;

	// An anchor glows while the Custodian yanks its chain.
	internal bool Pulls(int slot) => Action == Act.Yank && Arg == slot + 1 && Timer < PullTicks;

	// Four anchors hold the chains; while they stand the chains take most of each blow.
	public override void OnSpawn(IEntitySource source) {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = 0; i < 4; i++) {
			int index = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<CustodianAnchor>(), 0, NPC.whoAmI, MathHelper.PiOver4 + i * MathHelper.PiOver2);
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: index);
		}
	}

	public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
		if (Phase != 0) return;
		int standing = 0;
		foreach (CustodianAnchor anchor in Anchors())
			if (!anchor.Breaking) standing++;
		modifiers.FinalDamage *= 1f - 0.15f * standing;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<CustodianBag>()));
		LeadingConditionRule classic = new(new Conditions.NotExpert());
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<CustodianLink>(), 1, 14, 20));
		classic.OnSuccess(ItemDropRule.OneFromOptions(1, CustodianLoot.Weapons()));
		classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<CustodianShackle>(), 3));
		npcLoot.Add(classic);
	}
}
