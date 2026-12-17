using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Bridges;

// Lays a confirmed bridge one plank at a time. The server (or a single player game) places the tiles; clients only play the sound and dust.
public class BridgeBuilder : ModSystem
{
	private const int Interval = 3;

	private sealed class Job
	{
		public Plank[] Planks;
		public int Tile, Next, Wait;
		public bool Rope, Place;
	}

	private static readonly List<Job> jobs = [];

	public static void Start(bool rope, Point a, Point b) => jobs.Add(new() {
		Planks = BridgePlan.Path(a, b, rope), Tile = BridgePlan.TileOf(rope), Rope = rope, Place = Main.netMode != NetmodeID.MultiplayerClient,
	});

	public override void OnWorldUnload() => jobs.Clear();

	public override void PostUpdateEverything() {
		for (int i = jobs.Count - 1; i >= 0; i--) {
			Job job = jobs[i];
			if (--job.Wait > 0) continue;
			job.Wait = Interval;
			Lay(job, job.Next++);
			if (job.Next >= job.Planks.Length) jobs.RemoveAt(i);
		}
	}

	private static void Lay(Job job, int index) {
		Plank p = job.Planks[index];
		if (Main.netMode != NetmodeID.Server) Effects(p, job.Rope);
		if (!job.Place) return;
		if (Main.tile[p.X, p.Y].HasTile && Main.tileCut[Main.tile[p.X, p.Y].TileType]) WorldGen.KillTile(p.X, p.Y, false, false, true);
		if (!Main.tile[p.X, p.Y].HasTile) {
			WorldGen.PlaceTile(p.X, p.Y, job.Tile, true, true);
			if (p.Slope != 0 && Main.tile[p.X, p.Y].TileType == job.Tile) {
				Tile tile = Main.tile[p.X, p.Y];
				tile.Slope = (SlopeType)p.Slope;
				WorldGen.SquareTileFrame(p.X, p.Y);
			}
		}
		int last = job.Planks.Length - 1;
		if (index == 0 || index == last) {
			if (job.Rope) Stack(p.X, p.Y, -1, TileID.WoodenBeam, 2);
			else Stack(p.X, p.Y, 1, TileID.ObsidianBrick, 2);
		}
		if (!job.Rope && index == last / 2) Stack(p.X, p.Y, 1, TileID.Chain, 3);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, p.X - 1, p.Y - 4, 3, 9);
	}

	// Decoration only goes where the tiles are free.
	private static void Stack(int x, int y, int step, int type, int count) {
		for (int k = 1; k <= count; k++) {
			int ty = y + step * k;
			if (!WorldGen.InWorld(x, ty, 5) || Main.tile[x, ty].HasTile) return;
			WorldGen.PlaceTile(x, ty, type, true, true);
		}
	}

	private static void Effects(Plank p, bool rope) {
		Vector2 at = new(p.X * 16f, p.Y * 16f);
		SoundEngine.PlaySound(SoundID.Dig with { Pitch = rope ? 0f : -0.5f, Volume = 0.6f }, at);
		for (int i = 0; i < 3; i++) Dust.NewDustDirect(at, 16, 8, rope ? DustID.WoodFurniture : DustID.Obsidian, 0f, -1f);
	}
}
