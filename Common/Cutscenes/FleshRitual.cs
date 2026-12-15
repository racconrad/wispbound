using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Cutscenes;

/// <summary>A voodoo doll in lava no longer summons at once: the Guide is dragged to it and burns first.</summary>
public class FleshRitual : ModSystem
{
	internal const int Arrival = 60, Release = 200;

	private static Item doll;
	private static int slot, guide, age;
	// The game's own burning, kept to run it once the ritual is over.
	private static On_Item.orig_CheckLavaDeath finish;

	internal static bool Holds(NPC npc) => doll != null && npc.whoAmI == guide;

	public override void Load() => On_Item.CheckLavaDeath += Burn;

	public override void ClearWorld() => doll = null;

	// Leaving in the middle must not swallow the doll for nothing.
	// shortcut: a dedicated server shut down in those three seconds still loses it.
	public override void PreSaveAndQuit() {
		if (doll != null) Finish();
	}

	private static void Burn(On_Item.orig_CheckLavaDeath orig, Item self, int i) {
		if (self.type != ItemID.GuideVoodooDoll || Main.netMode == NetmodeID.MultiplayerClient) {
			orig(self, i);
			return;
		}
		// A second doll waits in the lava.
		if (doll != null) return;
		int found = NPC.FindFirstNPC(NPCID.Guide);
		// The game's own conditions for the Wall to come.
		if (found < 0 || self.position.Y / 16f < Main.maxTilesY - 205 || Main.wofNPCIndex >= 0 || NPC.AnyNPCs(NPCID.WallofFlesh)) {
			orig(self, i);
			return;
		}
		(doll, slot, guide, age) = (self.Clone(), i, found, 0);
		self.TurnToAir();
		self.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncItem, -1, -1, null, i);
		finish = orig;
		CutsceneSystem.Play(Scene.Flesh, doll.Center);
	}

	public override void PostUpdateWorld() {
		if (doll == null) return;
		NPC npc = Main.npc[guide];
		if (++age >= Release || !npc.active || npc.type != NPCID.Guide) Finish();
		else if (age >= Arrival) Hold(npc);
	}

	private static void Hold(NPC npc) {
		npc.Center = doll.Center - new Vector2(0f, 48f);
		npc.velocity = Vector2.Zero;
		npc.dontTakeDamage = npc.lavaImmune = true;
		if (age % 6 == 0 || age == Arrival) npc.netUpdate = true;
	}

	private static void Finish() {
		NPC npc = Main.npc[guide];
		if (npc.active && npc.type == NPCID.Guide) npc.dontTakeDamage = npc.lavaImmune = false;
		Item burnt = doll;
		doll = null;
		burnt.active = true;
		finish(burnt, slot);
	}
}
