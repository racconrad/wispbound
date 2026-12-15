using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vanilla.Temple;

namespace Wispbound.Common.Town.Routines;

/// <summary>
/// Carries a townsperson along a route. It moves them by itself, without collision, so platform stairs and hatches
/// work both ways; every place they land on is checked again before the step.
/// </summary>
internal class TownWalker
{
	private const float Speed = 1.3f;
	private const int Crouch = 12, Landing = 10, RampTicks = 18;
	private readonly List<Leg> legs;
	private Vector2 from;
	private Point? door;
	private int leg, tick, age;
	private float done;

	private TownWalker(List<Leg> legs) => this.legs = legs;

	public static Point CellOf(NPC npc) {
		Point cell = new((int)(npc.Center.X / 16f), (int)((npc.Bottom.Y - 2f) / 16f));
		// On a slope the feet are inside the tile they stand on.
		if (TownSpots.Solid(cell.X, cell.Y)) cell.Y--;
		return cell;
	}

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
		Vector2 to = new(next.X * 16f + 8f, (next.Y + 1) * 16f + TownSpots.Sink(next.X, next.Y));
		if (tick == 0) {
			if (!TownSpots.Stands(next.X, next.Y)) return false;
			(from, done) = (npc.Bottom, 0f);
			Open(npc, next);
		}
		tick++;
		age++;
		float dx = to.X - from.X, dy = to.Y - from.Y;
		if (Math.Abs(dx) > 24f || Math.Abs(dy) > 24f || Math.Abs(dx) < 2f && Math.Abs(dy) > 2f) Jump(npc, to, next.Hop);
		else Walk(npc, to);
		return true;
	}

	private void Walk(NPC npc, Vector2 to) {
		float length = Math.Max(1f, Vector2.Distance(from, to));
		// Sets off slowly and slows down again at the last step.
		float pace = Math.Min(1f, (age + 4f) / RampTicks);
		if (leg == legs.Count - 1) pace *= Math.Clamp((length - done) / 16f, 0.45f, 1f);
		done += Speed * pace;
		Vector2 delta = Vector2.Lerp(from, to, Math.Min(1f, done / length)) - npc.Bottom;
		// No vertical velocity on stairs, or the game shows them falling.
		npc.position.Y += delta.Y;
		Move(npc, new Vector2(delta.X, 0f));
		if (done >= length) NextLeg();
	}

	private void Jump(NPC npc, Vector2 to, int hop) {
		var jump = new TownJump(from.X, from.Y, to.X, to.Y, hop);
		if (tick <= Crouch) {
			npc.velocity = Vector2.Zero;
			if (Math.Abs(to.X - from.X) > 1f) npc.direction = npc.spriteDirection = Math.Sign(to.X - from.X);
		}
		else if (tick <= Crouch + jump.Ticks) {
			(float x, float y) = jump.At(tick - Crouch);
			Move(npc, new Vector2(x, y) - npc.Bottom);
		}
		else npc.velocity = Vector2.Zero;
		if (tick >= Crouch + jump.Ticks + Landing) NextLeg();
	}

	private static void Move(NPC npc, Vector2 velocity) {
		npc.velocity = velocity;
		if (Math.Abs(velocity.X) > 0.1f) npc.direction = npc.spriteDirection = Math.Sign(velocity.X);
	}

	private void NextLeg() => (leg, tick) = (leg + 1, 0);

	private void Open(NPC npc, Leg next) {
		if (door is { } open && Math.Abs(open.X - (int)(npc.Center.X / 16f)) > 1) Close();
		if (door != null || !TownSpots.IsDoor(Main.tile[next.X, next.Y])) return;
		int direction = next.X * 16f + 8f < npc.Center.X ? -1 : 1;
		if (!WorldGen.OpenDoor(next.X, next.Y, direction)) return;
		door = new Point(next.X, next.Y);
		NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, next.X, next.Y, direction);
	}

	public void Close() {
		if (door is { } open) TownDoors.Shut(open);
		door = null;
	}
}
