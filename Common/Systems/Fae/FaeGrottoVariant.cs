using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems.Fae
{
	public enum FaeGrottoVariant : byte
	{
		Crystal = 0,
		LanternCap = 1,
		Moonmoss = 2,
		Amber = 3,
		Blighted = 4,
	}

	public static class FaeGrottoSampler
	{
		public static FaeGrottoVariant SampleColumn(int cx, int cy) {
			int snow = 0, jungle = 0, desert = 0, evil = 0;
			int geodeTile = TileID.Amethyst;
			int prismTile = TileID.Amethyst;

			int top = Math.Max(40, (int)(Main.worldSurface * 0.35));
			int surfBottom = Math.Min(Main.maxTilesY - 40, (int)Main.rockLayer + 45);
			for (int dx = -12; dx <= 12; dx += 6) {
				int x = Math.Clamp(cx + dx, 20, Main.maxTilesX - 21);
				for (int y = top; y < surfBottom; y += 2) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					ushort id = t.TileType;
					if (IsEvil(id)) evil += 3;
					else if (IsSnow(id)) snow += 2;
					else if (IsJungleOrMushroom(id)) jungle += 2;
					else if (IsDesert(id)) desert += 2;
				}
			}

			int localTop = Math.Max((int)Main.rockLayer, cy - 80);
			int localBot = Math.Min(Main.UnderworldLayer - 20, cy + 60);
			for (int dx = -30; dx <= 30; dx += 10) {
				int x = Math.Clamp(cx + dx, 20, Main.maxTilesX - 21);
				for (int y = localTop; y < localBot; y += 4) {
					Tile t = Main.tile[x, y];
					if (!t.HasTile) continue;
					if (t.TileType == geodeTile || t.TileType == prismTile) snow += 8;
					else if (t.TileType == TileID.MushroomGrass) jungle += 8;
				}
			}

			if (evil >= 24 && evil >= snow && evil >= jungle && evil >= desert) return FaeGrottoVariant.Blighted;
			if (snow >= 24 && snow >= jungle && snow >= desert) return FaeGrottoVariant.Crystal;
			if (jungle >= 24 && jungle >= desert) return FaeGrottoVariant.LanternCap;
			if (desert >= 24) return FaeGrottoVariant.Amber;
			return FaeGrottoVariant.Moonmoss;
		}

		private static bool IsSnow(ushort id) =>
			id is TileID.SnowBlock or TileID.IceBlock or TileID.Slush
				or TileID.CorruptIce or TileID.FleshIce or TileID.HallowedIce;

		private static bool IsJungleOrMushroom(ushort id) =>
			id is TileID.JungleGrass or TileID.Mud or TileID.MushroomGrass or TileID.LivingMahogany;

		private static bool IsDesert(ushort id) =>
			id is TileID.Sand or TileID.HardenedSand or TileID.Sandstone or TileID.DesertFossil;

		private static bool IsEvil(ushort id) =>
			id is TileID.CorruptGrass or TileID.Ebonstone or TileID.Ebonsand or TileID.CorruptHardenedSand or TileID.CorruptSandstone
				or TileID.CrimsonGrass or TileID.Crimstone or TileID.Crimsand or TileID.CrimsonHardenedSand or TileID.CrimsonSandstone;
	}
}
