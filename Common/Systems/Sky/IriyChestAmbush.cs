using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Common.Systems.Sky;

// Opening a temple chest for the first time calls two Sirin Cantors down on whoever opened it.
public class IriyChestAmbush : ModPlayer
{
	private int lastChest = -1;

	public override void PostUpdate() {
		int chest = Player.chest;
		if (chest >= 0 && chest != lastChest && Main.netMode != NetmodeID.MultiplayerClient && IriySystem.HasTemple)
			Ambush(chest);
		lastChest = chest;
	}

	private void Ambush(int index) {
		Chest chest = Main.chest[index];
		if (chest == null || !IriySystem.TempleBounds.Contains(chest.x, chest.y) || !IriySystem.Ambushed.Add(new Point(chest.x, chest.y))) return;
		Vector2 origin = new(chest.x * 16f + 16f, chest.y * 16f);
		var source = new EntitySource_Misc("IriyChest");
		foreach (int side in new[] { -1, 1 }) {
			Vector2 at = origin + new Vector2(side * 170f, -130f);
			int npc = NPC.NewNPC(source, (int)at.X, (int)at.Y, ModContent.NPCType<SirinCantor>());
			if (npc >= Main.maxNPCs) continue;
			Main.npc[npc].target = Player.whoAmI;
			Main.npc[npc].netUpdate = true;
		}
	}
}
