using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.GlobalNPCs.Temple;

namespace Wispbound.Common.Town.Routines;

/// <summary>
/// Carries a townsperson along a route. It moves them by itself, without collision, so platform stairs and hatches
/// work both ways; every place they land on is checked again before the step.
/// </summary>
internal class TownWalker
{
	private const float Speed = 1.3f;
	private readonly List<Leg> legs;
	private Vector2 from;
	private Point? door;
	private int leg, tick, ticks;

	private TownWalker(List<Leg> legs) => this.legs = legs;

	public static Point CellOf(NPC npc) => new((int)(npc.Center.X / 16f), (int)((npc.Bottom.Y - 2f) / 16f));

	public static TownWalker To(NPC npc, Spot spot) {
		Point cell = CellOf(npc);
		var path = TemplePath.Find((cell.X, cell.Y), (spot.X, spot.Y), 1, 3, 6, TownSpots.Solid, TownSpots.Floor, true);
		if (path == null) return null;
		path.Add((spot.X, spot.Y));
		return new(TownLegs.From((cell.X, cell.Y), path, TownSpots.Floor));
	}

	/// <summary>Moves one tick. False once there is nowhere left to go, or the way is gone.</summary>
	public bool Step(NPC npc, out bool arrived) {
		arrived = leg >= legs.Count;
		if (arrived) return false;
		Leg next = legs[leg];
		Vector2 to = new(next.X * 16f + 8f, (next.Y + 1) * 16f);
		if (tick == 0) {
			if (!TownSpots.Stands(next.X, next.Y)) return false;
			from = npc.Bottom;
			ticks = Math.Max(1, (int)MathF.Ceiling(Vector2.Distance(from, to) / Speed));
			Open(npc, next);
		}
		float t = ++tick / (float)ticks;
		Vector2 spot = Vector2.Lerp(from, to, t);
		bool hop = Math.Abs(to.X - from.X) > 24f || Math.Abs(to.Y - from.Y) > 24f;
		if (hop) spot.Y -= (next.Hop * 16f + 8f) * 4f * t * (1f - t);
		Vector2 delta = spot - npc.Bottom;
		if (hop) npc.velocity = delta;
		else {
			// No vertical velocity on stairs, or the game shows them falling.
			npc.position.Y += delta.Y;
			npc.velocity = new Vector2(delta.X, 0f);
		}
		if (Math.Abs(delta.X) > 0.1f) npc.direction = npc.spriteDirection = Math.Sign(delta.X);
		if (tick >= ticks) (leg, tick) = (leg + 1, 0);
		return true;
	}

	private void Open(NPC npc, Leg next) {
		if (door is { } open && Math.Abs(open.X - (int)(npc.Center.X / 16f)) > 1) Close();
		if (door != null || !TownSpots.IsDoor(Main.tile[next.X, next.Y])) return;
		int direction = next.X * 16f + 8f < npc.Center.X ? -1 : 1;
		if (!WorldGen.OpenDoor(next.X, next.Y, direction)) return;
		door = new Point(next.X, next.Y);
		NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, next.X, next.Y, direction);
	}

	public void Close() {
		if (door is not { } open || !WorldGen.CloseDoor(open.X, open.Y, false)) return;
		NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 1, open.X, open.Y);
		door = null;
	}
}
