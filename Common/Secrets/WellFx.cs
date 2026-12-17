using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Secrets;

// Near a wishing tree leaves keep coming down, fireflies gather at night and the water glints.
public sealed class WellFx : ModSystem
{
	private const float Range = 1300f;

	// Where the water of each tree begins; null for a site that holds no tree, such as the gate.
	private static readonly Dictionary<Rectangle, Vector2?> found = new();

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void OnWorldUnload() => found.Clear();

	public override void PostUpdateEverything() {
		if (Main.gameMenu || !Effects.Ambient || Main.netMode == NetmodeID.Server) return;
		foreach (Rectangle area in WellSite.All) {
			Vector2 centre = WellTree.CrownAt(area);
			if (area.Y > Main.worldSurface || Main.LocalPlayer.Distance(centre) > Range || Water(area) is not Vector2 water) continue;
			if (Main.rand.NextBool(14)) Leaf(centre);
			if (Main.rand.NextBool(7)) Glint(water);
			if (!Main.dayTime && Main.rand.NextBool(18)) Firefly(centre + new Vector2(0f, 170f));
		}
	}

	private static Vector2? Water(Rectangle area) {
		if (found.TryGetValue(area, out Vector2? seen)) return seen;
		bool tree = false;
		Vector2? water = null;
		for (int j = area.Top; j < area.Bottom; j++) {
			int first = -1, last = -1;
			for (int i = area.Left; i < area.Right; i++) {
				Tile tile = Main.tile[i, j];
				tree |= tile.HasTile && tile.TileType == TileID.LivingWood;
				if (tile.LiquidAmount == 0) continue;
				if (first < 0) first = i;
				last = i;
			}
			if (first >= 0 && water == null) water = new Vector2((first + last + 1) * 8f, j * 16f);
		}
		return found[area] = tree ? water : null;
	}

	private static void Leaf(Vector2 crown) {
		Vector2 at = crown + new Vector2(Main.rand.NextFloat(-110f, 110f), Main.rand.NextFloat(-40f, 50f));
		Dust leaf = Dust.NewDustPerfect(at, DustID.Grass, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), 0.5f), 0, default, 1.1f);
		leaf.noGravity = true;
		leaf.velocity.Y = Main.rand.NextFloat(0.4f, 0.9f);
	}

	private static void Glint(Vector2 water) =>
		new SparkParticle(water + new Vector2(Main.rand.NextFloat(-14f, 14f), 4f), new Vector2(0f, -0.3f), new Color(200, 235, 255), 0.7f, 40, 0.98f).Emit();

	private static void Firefly(Vector2 around) =>
		new GlowParticle(around + Main.rand.NextVector2Circular(220f, 90f), Main.rand.NextVector2Circular(0.5f, 0.5f), new Color(210, 255, 120), 0.6f, 150, 0.99f).Emit();
}
