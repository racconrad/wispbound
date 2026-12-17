using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Keepers;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// The Librarian: shelves on marked spots, silence seals underfoot, and books that circle and fly one by one. It steps
// between pages instead of drifting, and follows a fixed script per phase (see Librarian.Script.cs).
public partial class Librarian : KeeperBoss
{
	protected override int Frames => 42;
	protected override int Life => 18000;
	protected override int Armor => 25;
	protected override int Contact => 60;
	protected override float[] Turns => [0.5f, 0.2f];
	protected override bool Still => true;
	// The script paces the fight; the base timer never fires an attack.
	protected override int Gap(int phase) => int.MaxValue;
	protected override void Attack() { }

	public override void SetDefaults() {
		base.SetDefaults();
		NPC.width = 64;
		NPC.height = 110;
		NPC.spriteDirection = -1;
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

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LibrarianPage>(), 1, 12, 18));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ArchiveTome>(), 2));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ReadingLamp>(), 3));
	}
}
