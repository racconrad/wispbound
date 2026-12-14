using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Platforms the Golem knocks out of its sanctum. They are only switched off, and come back after the fight.</summary>
public class SanctumPlatforms : ModSystem
{
	public static void Break() => Set(true);

	public override void PostUpdateWorld() {
		if (Main.GameUpdateCount % 60 == 0 && !NPC.AnyNPCs(NPCID.Golem))
			Set(false);
	}

	private static void Set(bool off) {
		foreach ((RoomKind kind, Rectangle room) in StructureRooms.All) {
			if (kind != RoomKind.Sanctum)
				continue;
			bool changed = false;
			for (int x = room.X; x < room.Right; x++)
				for (int y = room.Y; y < room.Bottom; y++) {
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile || tile.TileType != TileID.Platforms || tile.IsActuated == off)
						continue;
					tile.IsActuated = off;
					changed = true;
					if (off && !Main.dedServ)
						Dust.NewDust(new Vector2(x, y) * 16f, 16, 16, DustID.Stone);
				}
			if (changed && Main.netMode == NetmodeID.Server)
				NetMessage.SendTileSquare(-1, room.X, room.Y, room.Width, room.Height);
		}
	}
}
