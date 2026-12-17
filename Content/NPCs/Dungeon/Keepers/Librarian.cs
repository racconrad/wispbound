using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Keepers;
using Wispbound.Content.Projectiles.Boss.Keepers;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

// The Librarian: shelves on marked spots, silence seals underfoot, and books that circle and fly one by one.
public class Librarian : KeeperBoss
{
	protected override int Look => NPCID.Necromancer;
	protected override int Life => 18000;
	protected override int Armor => 25;
	protected override int Contact => 60;
	protected override float[] Turns => [0.5f, 0.0f];
	protected override int Gap(int phase) => phase == 0 ? 110 : 80;
	private int last = -1;

	protected override void Attack() {
		int pick;
		do pick = Main.rand.Next(3); while (pick == last);
		last = pick;
		Vector2 at = Target.Center;
		switch (pick) {
			case 0:
				for (int i = 0; i < (Phase == 0 ? 4 : 6); i++)
					Spawn<FallingShelf>(Floor(at + new Vector2(Main.rand.NextFloat(-320f, 320f), 0f)) - new Vector2(0f, 560f), Vector2.Zero, 70, 0f, 0f);
				break;
			case 1: Spawn<SilenceSeal>(Floor(at) - new Vector2(0f, 6f), Vector2.Zero, 60); break;
			default:
				int books = Phase == 0 ? 6 : 8;
				for (int i = 0; i < books; i++) Spawn<OrbitBook>(NPC.Center, Vector2.Zero, 50, NPC.whoAmI, i + books * 0.01f);
				break;
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LibrarianPage>(), 1, 12, 18));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ArchiveTome>(), 2));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ReadingLamp>(), 3));
	}
}
