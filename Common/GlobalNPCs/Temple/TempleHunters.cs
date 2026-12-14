using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.GlobalNPCs.Temple;

/// <summary>The temple's creatures find their way through the labyrinth instead of pushing at its walls.</summary>
public class TempleHunters : GlobalNPC
{
	private const int Rethink = 20, Jump = 16;
	private const float Sight = 1200f, Gravity = 0.3f;
	private List<(int X, int Y)> path;
	private int clock, dropping, wholeLife;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => Hunts(npc.type);

	internal static bool Hunts(int type) => type is NPCID.Lihzahrd or NPCID.LihzahrdCrawler or NPCID.FlyingSnake;

	internal static bool InTemple(NPC npc) {
		Point at = npc.Center.ToTileCoordinates();
		return WorldGen.InWorld(at.X, at.Y, 60) && Main.tile[at.X, at.Y].WallType == WallID.LihzahrdBrickUnsafe;
	}

	public override bool? CanFallThroughPlatforms(NPC npc) => dropping > 0 ? true : null;

	// The game curls a lizard below 55% life into a crawler, so it reads as unhurt while the game's AI looks at it.
	public override bool PreAI(NPC npc) {
		if (npc.type == NPCID.Lihzahrd) (wholeLife, npc.lifeMax) = (npc.lifeMax, Math.Max(1, npc.life));
		return true;
	}

	public override void PostAI(NPC npc) {
		if (wholeLife > 0) (npc.lifeMax, wholeLife) = (wholeLife, 0);
		if (dropping > 0) dropping--;
		if (npc.GetGlobalNPC<TempleAttacks>().Busy || !npc.HasValidTarget || !InTemple(npc)) {
			path = null;
			return;
		}
		Player target = Main.player[npc.target];
		bool flies = npc.type == NPCID.FlyingSnake;
		// In the open the game's own chase is enough.
		bool clear = Collision.CanHitLine(npc.position, npc.width, npc.height, target.position, target.width, target.height)
			&& (flies || Math.Abs(target.Bottom.Y - npc.Bottom.Y) < 64f);
		if (clear || Vector2.Distance(npc.Center, target.Center) > Sight) {
			path = null;
			return;
		}
		int width = (npc.width + 15) / 16, height = (npc.height + 15) / 16;
		var cell = ((int)((npc.Center.X - width * 8f) / 16f + 0.5f), (int)((npc.Bottom.Y - 2f) / 16f));
		if (path == null || ++clock >= Rethink) {
			clock = npc.whoAmI % 5;
			var goal = ((int)(target.position.X / 16f), (int)((target.Bottom.Y - 2f) / 16f));
			path = TemplePath.Find(cell, goal, width, height, flies ? 0 : Jump, Solid, Floor);
		}
		if (path == null) return;
		Advance(cell);
		if (path.Count == 0) return;
		if (flies) Fly(npc, width, height);
		else Walk(npc, cell, width);
		npc.direction = npc.spriteDirection = npc.velocity.X < 0f ? -1 : 1;
	}

	private static bool Solid(int x, int y) => !WorldGen.InWorld(x, y, 2) || WorldGen.SolidTile(x, y);

	private static bool Floor(int x, int y) => Solid(x, y) || Main.tile[x, y].HasTile && Main.tileSolidTop[Main.tile[x, y].TileType];

	// Drops the steps already behind, so the head of the path is the next one.
	private void Advance((int X, int Y) cell) {
		for (int i = Math.Min(path.Count, 6) - 1; i >= 0; i--)
			if (Math.Abs(path[i].X - cell.X) + Math.Abs(path[i].Y - cell.Y) <= 1) {
				path.RemoveRange(0, i + 1);
				return;
			}
	}

	private void Fly(NPC npc, int width, int height) {
		(int x, int y) = path[Math.Min(2, path.Count - 1)];
		Vector2 spot = new(x * 16f + width * 8f, (y + 1) * 16f - height * 8f);
		npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(spot) * 4f, 0.18f);
	}

	private void Walk(NPC npc, (int X, int Y) cell, int width) {
		float speed = npc.type == NPCID.LihzahrdCrawler ? 3.2f : 2.6f;
		(int X, int Y) ahead = path[Math.Min(2, path.Count - 1)];
		float To(int column) => column * 16f + width * 8f - npc.Center.X;
		if (npc.velocity.Y != 0f) {
			npc.velocity.X = MathHelper.Lerp(npc.velocity.X, Math.Clamp(To(ahead.X) / 12f, -speed, speed), 0.2f);
			return;
		}
		int top = cell.Y, column = cell.X;
		for (int i = 0; i < path.Count && i < 14; i++)
			if (path[i].Y < top) (column, top) = path[i];
		if (top < cell.Y && path[Math.Min(3, path.Count - 1)].Y < cell.Y) {
			float rise = (cell.Y - top) * 16f + 24f, speedUp = MathF.Sqrt(2f * Gravity * rise);
			npc.velocity = new Vector2(Math.Clamp(To(column) / (speedUp / Gravity), -speed, speed), -speedUp);
			npc.netUpdate = true;
			return;
		}
		if (path[Math.Min(1, path.Count - 1)].Y > cell.Y) dropping = 12;
		float away = To(ahead.X);
		npc.velocity.X = Math.Abs(away) < 4f ? 0f : Math.Sign(away) * speed;
	}
}
