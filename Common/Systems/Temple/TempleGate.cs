using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The altar answers as soon as both pillars hold their keys, with or without Plantera down.</summary>
public class TempleGate : ModSystem
{
	private const int SayEvery = 60 * 5;
	private static uint saidAt;

	public override void Load() => On_Player.TileInteractionsUse += Use;

	private static void Use(On_Player.orig_TileInteractionsUse orig, Player self, int x, int y) {
		Tile tile = Main.tile[x, y];
		bool used = self.whoAmI == Main.myPlayer && self.releaseUseTile && self.tileInteractAttempted;
		if (!tile.HasTile || tile.TileType != TileID.LihzahrdAltar) {
			orig(self, x, y);
			return;
		}
		if (TempleSeal.Locked) {
			if (used && ChatNotice.Ready(ref saidAt, SayEvery))
				Main.NewText(Language.GetTextValue("Mods.Wispbound.Temple.Dormant"), new Color(255, 190, 90));
			return;
		}
		if (!DownedBossSystem.Downed.Contains("MirePrism")) {
			if (used && ChatNotice.Ready(ref saidAt, SayEvery))
				Main.NewText(Language.GetTextValue("Mods.Wispbound.Temple.NeedsPrism"), new Color(255, 190, 90));
			return;
		}
		// Vanilla reads this flag to refuse the power cell; it is only borrowed for the call.
		bool plantera = NPC.downedPlantBoss;
		NPC.downedPlantBoss = true;
		try {
			orig(self, x, y);
		}
		finally {
			NPC.downedPlantBoss = plantera;
		}
	}
}
