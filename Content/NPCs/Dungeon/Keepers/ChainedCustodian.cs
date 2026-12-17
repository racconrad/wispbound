using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Keepers;
using Wispbound.Content.Projectiles.Boss.Keepers;
using Wispbound.Content.Projectiles.Boss.Mire;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// The Chained Custodian: a giant spirit tied to the seal under the dungeon. Chained it cannot move; each chain that
// snaps frees more of it.
public class ChainedCustodian : KeeperBoss
{
	protected override int Look => NPCID.DungeonGuardian;
	protected override int Life => 48000;
	protected override int Armor => 32;
	protected override int Contact => 80;
	protected override float[] Turns => [0.7f, 0.35f];
	protected override bool Still => Phase == 0;
	protected override int Gap(int phase) => phase switch { 0 => 120, 1 => 100, _ => 85 };
	private int last = -1;

	private int AnchorsLeft {
		get {
			int alive = 0;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.type == ModContent.NPCType<CustodianAnchor>() && (int)npc.ai[0] == NPC.whoAmI) alive++;
			return alive;
		}
	}

	// Four anchors hold the chains; while they stand the chains take most of each blow.
	public override void OnSpawn(IEntitySource source) {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = 0; i < 4; i++) {
			int index = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<CustodianAnchor>(), 0, NPC.whoAmI, MathHelper.PiOver4 + i * MathHelper.PiOver2);
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: index);
		}
	}

	public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
		if (Phase == 0) modifiers.FinalDamage *= 1f - 0.15f * AnchorsLeft;
	}

	protected override void PhaseChanged(int phase) {
		if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item149, NPC.Center);
		if (phase != 1) return;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.type == ModContent.NPCType<CustodianAnchor>() && (int)npc.ai[0] == NPC.whoAmI) npc.active = false;
	}

	protected override void Attack() {
		int pick;
		do pick = Main.rand.Next(2); while (pick == last);
		last = pick;
		Vector2 at = Target.Center;
		switch (Phase * 2 + pick) {
			case 0:
				for (int i = 0; i < 5; i++) Spawn<IronLink>(at + new Vector2((i - 2) * 140f + Main.rand.NextFloat(-40f, 40f), -520f), Vector2.Zero, 65);
				break;
			case 1:
				float gap = Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi);
				for (int i = 0; i < 3; i++) Spawn<BellRing>(NPC.Center, Vector2.Zero, 60, i * 60f, gap + i * 2.1f);
				break;
			case 2: Spawn<Shackle>(at, Vector2.Zero, 65, 0f, Main.rand.NextFloat(-MathHelper.Pi, MathHelper.Pi)); break;
			case 3:
				for (int i = 0; i < 6; i++) Spawn<Prisoner>(Floor(at + new Vector2(Main.rand.NextFloat(-400f, 400f), 0f)), Vector2.Zero, 50);
				break;
			case 4:
				Vector2 slam = Floor(at);
				NPC.Center = new Vector2(at.X, slam.Y - 160f);
				for (int i = 0; i < 7; i++) Spawn<Rubble>(slam - new Vector2(0f, 40f), new Vector2((i - 3) * 2.2f, -9f - Main.rand.NextFloat(3f)), 75);
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
				break;
			default:
				Spawn<ChainArc>(NPC.Center, Vector2.Zero, 70, NPC.whoAmI, 170f);
				Spawn<ChainArc>(NPC.Center, Vector2.Zero, 70, NPC.whoAmI, -300f);
				break;
		}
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
