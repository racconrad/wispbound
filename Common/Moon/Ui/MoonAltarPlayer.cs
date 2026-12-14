using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Content.NPCs.Town;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon.Ui;

// The weapon laid on the priestess's panel. It is saved with the character, so closing the game never loses it.
public class MoonAltarPlayer : ModPlayer
{
	private const float Reach = 320f;

	public Item Offered = new();
	public Blessing Chosen;
	public bool heard;
	public int Priestess = -1;
	// The panel's refusal animation: what went wrong and how long it still shows.
	public string Refused;
	public int RefusedTicks;

	private int asked = -1;

	public bool Open => Priestess >= 0;
	public bool RiteRunning => Player.ownedProjectileCounts[ModContent.ProjectileType<MoonRiteProj>()] > 0;

	// Asked from a chat button, while the game is still drawing the chat: closing it there breaks that drawing.
	public void Show(NPC npc) => asked = npc.whoAmI;

	private void OpenPanel() {
		Priestess = asked;
		asked = -1;
		Chosen = Blessing.None;
		RefusedTicks = 0;
		Player.SetTalkNPC(-1);
		Main.npcChatText = "";
		Main.playerInventory = true;
	}

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer) return;
		if (RefusedTicks > 0) RefusedTicks--;
		if (asked >= 0) OpenPanel();
		else if (Open) {
			NPC npc = Main.npc[Priestess];
			if (!Main.playerInventory || Player.talkNPC >= 0 || !npc.active || npc.type != ModContent.NPCType<MoonPriestess>()
				|| Player.Distance(npc.Center) > Reach)
				Priestess = -1;
		}
		if (!Open && !RiteRunning && !Offered.IsAir) {
			Player.QuickSpawnItem(Player.GetSource_Misc("MoonAltar"), Offered, Offered.stack);
			Offered = new Item();
		}
	}

	public override void SaveData(TagCompound tag) {
		if (!Offered.IsAir) tag["moonOffered"] = ItemIO.Save(Offered);
		if (heard) tag["moonHeard"] = true;
	}

	public override void LoadData(TagCompound tag) {
		Offered = tag.ContainsKey("moonOffered") ? ItemIO.Load(tag.GetCompound("moonOffered")) : new Item();
		Priestess = -1;
		heard = tag.GetBool("moonHeard");
	}
}
