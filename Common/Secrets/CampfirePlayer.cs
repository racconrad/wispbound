using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Secrets;

// Sit by a fire at night with the right company and they talk: once a night each.
public class CampfirePlayer : ModPlayer
{
	private const int Settle = 180, Stories = 4, Jokes = 4;
	private const float Near = 320f;

	private int seated, told;

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer || !WispboundClientConfig.Now.CampfireTalks) return;
		if (Main.dayTime) told = 0;
		seated = !Main.dayTime && Player.sitting.isSitting && Main.SceneMetrics.HasCampfire ? seated + 1 : 0;
		if (seated < Settle) return;
		seated = 0;
		bool full = Main.GetMoonPhase() == MoonPhase.Full;
		if (full && Speak(0, ModContent.NPCType<MoonPriestess>()) is { } priestess) Say(priestess, "Priestess" + Main.rand.Next(Stories));
		else if (full && Speak(1, NPCID.Dryad) is { } dryad) Say(dryad, "Dryad" + Main.rand.Next(Stories));
		else if (Speak(2, NPCID.PartyGirl) is { } party) Treat(party);
	}

	private NPC Speak(int who, int type) {
		if ((told & 1 << who) != 0) return null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.type == type && npc.DistanceSQ(Player.Center) < Near * Near) {
				told |= 1 << who;
				return npc;
			}
		return null;
	}

	private void Treat(NPC party) {
		if (Main.rand.NextBool()) {
			Say(party, "Cake");
			Player.QuickSpawnItem(party.GetSource_GiftOrReward(), ItemID.SliceOfCake);
			return;
		}
		Say(party, "Joke" + Main.rand.Next(Jokes));
		for (int i = 0; i < 12; i++)
			Projectile.NewProjectile(Player.GetSource_FromThis(), party.Top, Main.rand.NextVector2Circular(6f, 6f) - Vector2.UnitY * 4f,
				ProjectileID.ConfettiGun, 0, 0f, Player.whoAmI);
	}

	private static void Say(NPC npc, string key) =>
		Main.NewText(npc.GivenOrTypeName + ": " + Language.GetTextValue("Mods.Wispbound.Campfire." + key), new Color(255, 205, 140));
}
