using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// Everybody introduces themselves. Only what is shown changes: no character or world keeps the new name.
public class WizardNames : ModSystem
{
	internal const string Prefix = "I'm the wizard ";

	public override void Load() {
		// Townsfolk have a name of their own, which the type name hook never sees.
		Introduce(nameof(NPC.FullName));
		Introduce(nameof(NPC.GivenOrTypeName));
		On_PlayerDeathReason.GetDeathText += (orig, reason, name) => orig(reason, WizardWorld.On ? Prefix + name : name);
		On_ChatHelper.DisplayMessage += Chat;
		On_NewMultiplayerClosePlayersOverlay.Draw += (orig, overlay) => Renamed(() => orig(overlay));
	}

	private static void Introduce(string property) => MonoModHooks.Add(typeof(NPC).GetProperty(property).GetGetMethod(),
		(Func<NPC, string> orig, NPC npc) => WizardWorld.On && npc.HasGivenName ? Prefix + orig(npc) : orig(npc));

	private static void Chat(On_ChatHelper.orig_DisplayMessage orig, NetworkText text, Color color, byte author) =>
		Renamed(() => orig(text, color, author));

	// The game reads the name straight off the player, so it is lent the longer one for that moment only.
	private static void Renamed(Action show) {
		if (!WizardWorld.On) {
			show();
			return;
		}
		string[] names = new string[Main.maxPlayers];
		for (int i = 0; i < Main.maxPlayers; i++) {
			if (Main.player[i] is not { active: true } player) continue;
			names[i] = player.name;
			player.name = Prefix + player.name;
		}
		try {
			show();
		}
		finally {
			for (int i = 0; i < Main.maxPlayers; i++)
				if (names[i] != null) Main.player[i].name = names[i];
		}
	}
}

public class WizardTypeNames : GlobalNPC
{
	public override void ModifyTypeName(NPC npc, ref string typeName) {
		if (WizardWorld.On && !npc.HasGivenName) typeName = WizardNames.Prefix + typeName;
	}
}
