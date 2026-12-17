using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Content.Items.Lost;

namespace Wispbound.Common.Secrets;

// A buried passage ending in falling water; the hall behind it holds a weapon on a plinth.
internal static class WaterfallRoom
{
	public static void Build() {
		string[] plan = SecretPlans.Falls;
		for (int tries = 0; tries < 4000; tries++) {
			var area = new Rectangle(WorldGen.genRand.Next(300, Main.maxTilesX - 330),
				WorldGen.genRand.Next((int)Main.worldSurface + 30, (int)Main.rockLayer + 60), plan[0].Length, plan.Length);
			if (!SecretSites.Safe(area)) continue;
			StructureBuilder.Build(plan, SecretStyles.Falls, area);
			Furnish(area);
			return;
		}
	}

	private static void Furnish(Rectangle area) {
		int floor = area.Bottom - 2;
		WorldGen.PlaceObject(area.Left + 2, floor, TileID.Signs, true);
		int sign = Sign.ReadSign(area.Left + 2, floor - 1);
		if (sign >= 0) Sign.TextSign(sign, Language.GetTextValue("Mods.Wispbound.Waterfall.Clue"));
		WorldGen.PlaceObject(area.Left + 15, floor, ModContent.TileType<FallsPedestal>(), true,
			WorldGen.genRand.Next(FallsWeapons.All.Length));
	}
}
