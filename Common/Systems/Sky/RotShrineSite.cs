using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Utilities;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems.Sky.Islands;
using Wispbound.Common.Systems.Sky.Islands.Designs;

namespace Wispbound.Common.Systems.Sky;

// Rises with the Iriy temple, far from everything so it cannot spread: the only source of the world's missing evil.
internal static class RotShrineSite
{
	public static bool Raised => SkyIslandRegistry.Islands.Any(island => island.Theme == IslandTheme.Rot);

	public static void TryRaise() {
		bool crimson = !WorldGen.crimson;
		IslandPlan plan = RotShrine.Build(new Random(WorldGen.genRand.Next()), crimson);
		for (int attempt = 0; attempt < 600; attempt++) {
			int left = WorldGen.genRand.Next((int)(Main.maxTilesX * 0.1), (int)(Main.maxTilesX * 0.9) - plan.Width);
			int top = WorldGen.genRand.Next(55, Math.Max(57, (int)(Main.worldSurface * 0.3)));
			if (Math.Abs(left + plan.Width / 2 - Main.spawnTileX) < 250) continue;
			if (!IriyTemple.Clear(new Rectangle(left - 40, top - 30, plan.Width + 80, plan.Height + 60))) continue;
			Raise(plan, left, top, crimson);
			return;
		}
	}

	private static void Raise(IslandPlan plan, int left, int top, bool crimson) {
		IslandPainter.Paint(plan, left, top, (x, y, style) => Chest(x, y, style, crimson), crimson);
		SkyIslandRegistry.Add(new Point(left + plan.Anchor.X, top + plan.Anchor.Y), IslandTheme.Rot);
		if (Main.netMode == NetmodeID.Server) {
			NetMessage.SendTileSquare(-1, left, top, plan.Width, plan.Height);
			NetMessage.SendData(MessageID.WorldData);
		}
		string side = left + plan.Width / 2 < Main.maxTilesX / 2 ? "West" : "East";
		BlueMoon.Announce("Mods.Wispbound.Night.Rot" + side, crimson ? new Color(255, 90, 80) : new Color(180, 120, 255));
	}

	private static void Chest(int x, int y, int style, bool crimson) {
		// The locked chest opens as in the dungeon: after Plantera, with the key kept in the other one.
		bool locked = style is RotShrine.LockedCorruption or RotShrine.LockedCrimson;
		int index = WorldGen.PlaceChest(x, y + 1, TileID.Containers, false, style);
		if (index < 0 || index >= Main.maxChests) return;
		Chest chest = Main.chest[index];
		UnifiedRandom r = WorldGen.genRand;
		(int Item, int Stack)[] loot = locked
			? [(crimson ? ItemID.VampireKnives : ItemID.ScourgeoftheCorruptor, 1), (ItemID.GoldCoin, r.Next(10, 16)),
				(ItemID.GreaterHealingPotion, r.Next(5, 9))]
			: [(crimson ? ItemID.CrimsonKey : ItemID.CorruptionKey, 1), (ItemID.SoulofNight, r.Next(8, 13)),
				(crimson ? ItemID.Ichor : ItemID.CursedFlame, r.Next(10, 16)),
				(crimson ? ItemID.Vertebrae : ItemID.RottenChunk, r.Next(10, 16)),
				(crimson ? ItemID.CrimtaneOre : ItemID.DemoniteOre, r.Next(30, 46)),
				(crimson ? ItemID.ViciousMushroom : ItemID.VileMushroom, r.Next(5, 9)),
				(crimson ? ItemID.CrimsonSeeds : ItemID.CorruptSeeds, r.Next(5, 9)),
				(crimson ? ItemID.CrimstoneBlock : ItemID.EbonstoneBlock, r.Next(50, 81))];
		for (int i = 0; i < loot.Length; i++) {
			chest.item[i].SetDefaults(loot[i].Item);
			chest.item[i].stack = loot[i].Stack;
		}
		WorldStructure.Sync(x, y, 2, 2, index, style);
	}
}
