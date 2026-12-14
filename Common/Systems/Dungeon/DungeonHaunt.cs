using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Once Plantera has fallen the dungeon dims by a quarter and wisps of ectoplasm drift up now and then.</summary>
public class DungeonHaunt : ModSystem
{
	private const float Dim = 0.75f;
	private float light = 1f;

	private static bool Haunted => NPC.downedPlantBoss && Main.LocalPlayer.ZoneDungeon;

	public override void ModifyLightingBrightness(ref float scale) {
		light = MathHelper.Lerp(light, Haunted ? Dim : 1f, 0.03f);
		scale *= light;
	}

	public override void PostUpdateDusts() {
		if (Main.dedServ || Main.gamePaused || !Haunted || !Main.rand.NextBool(20))
			return;
		Vector2 at = Main.LocalPlayer.Center + new Vector2(Main.rand.NextFloat(-720f, 720f), Main.rand.NextFloat(-420f, 420f));
		Point cell = at.ToTileCoordinates();
		if (!WorldGen.InWorld(cell.X, cell.Y, 5) || WorldGen.SolidTile(cell.X, cell.Y) || !Main.wallDungeon[Main.tile[cell.X, cell.Y].WallType])
			return;
		// One wisp: a bright head and a thinning tail under it.
		var drift = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.6f, 1.2f));
		for (int i = 0; i < 6; i++)
			Dust.NewDustPerfect(at - drift * i * 4f, DustID.DungeonSpirit, drift * (1f - i * 0.1f), 80, default,
				1.8f - i * 0.22f).noGravity = true;
	}
}
