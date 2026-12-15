using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Menace;

// Smashing an orb, a heart or an altar is heard by the whole world around.
public class AgitationTiles : GlobalTile
{
	public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem) {
		if (fail || effectOnly || WorldGen.gen || Main.netMode == NetmodeID.MultiplayerClient || !Menace.On
			|| type is not (TileID.ShadowOrbs or TileID.DemonAltar)) return;
		Tile tile = Main.tile[i, j];
		if (tile.TileFrameX % (type == TileID.DemonAltar ? 54 : 36) != 0 || tile.TileFrameY % 36 != 0) return;
		Vector2 at = new(i * 16f, j * 16f);
		Main.player[Player.FindClosest(at, 16, 16)].GetModPlayer<AgitationPlayer>().Stir(Agitation.Break);
	}
}
