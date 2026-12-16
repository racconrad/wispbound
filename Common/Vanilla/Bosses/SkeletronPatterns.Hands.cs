using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// The hand moves: the head decides, and SkeletronHandPuppet (below) steers the hand NPCs, which run after it.
	public partial class SkeletronPatterns
	{
		private enum Move { None, Slam, Clap, Sweep }

		private const int RaiseTicks = 36, ClapTicks = 34, SweepWait = 40, MoveTicks = 90;
		private Move move;
		private int moveClock, slamHand, sweepSide;
		private ulong lastTick;
		private bool landed;
		private Vector2 anchor;

		private static int HandCount(NPC head) {
			int count = 0;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.type == NPCID.SkeletronHand && (int)npc.ai[1] == head.whoAmI) count++;
			return count;
		}

		private static NPC NearestHand(NPC head, Player target) {
			NPC best = null;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.type == NPCID.SkeletronHand && (int)npc.ai[1] == head.whoAmI
					&& (best == null || npc.DistanceSQ(target.Center) < best.DistanceSQ(target.Center)))
					best = npc;
			return best;
		}

		// The hand nearer to the player rises above them, then drops; the ground answers with bone, spreading out.
		private void Slam(NPC npc, Player target) {
			if (NearestHand(npc, target) is not { } hand) return;
			move = Move.Slam;
			slamHand = hand.whoAmI;
			Begin(target.Center);
		}

		// Both hands meet above the player; the clap calls skulls.
		private void Clap(NPC npc, Player target) {
			move = Move.Clap;
			Begin(target.Center + new Vector2(0f, -230f));
		}

		// The nearer hand draws out to one side of the player and rakes across to the other.
		private void Sweep(NPC npc, Player target) {
			if (NearestHand(npc, target) is not { } hand) return;
			move = Move.Sweep;
			slamHand = hand.whoAmI;
			sweepSide = hand.Center.X >= target.Center.X ? 1 : -1;
			Begin(SweepLine(target));
		}

		// Along the floor when the player is near it, so the hand rakes the ground.
		private static Vector2 SweepLine(Player target) {
			float floor = Ground(target.Center).Y - 24f;
			return new Vector2(target.Center.X, floor - target.Center.Y < 150f ? floor : target.Center.Y);
		}

		private void Begin(Vector2 at) {
			moveClock = 0;
			landed = false;
			anchor = at;
		}

		private void TickHands(NPC npc, Player target) {
			lastTick = Main.GameUpdateCount;
			if (move == Move.None) return;
			moveClock++;
			if (move == Move.Slam && moveClock < RaiseTicks - 12) anchor = target.Center;
			if (move == Move.Sweep && moveClock < SweepWait - 12) anchor = SweepLine(target);
			if (move == Move.Sweep && moveClock == SweepWait && Main.npc[slamHand] is { active: true } raking)
				Tell(raking, 30, BossTell.Kind.Drag);
			if (moveClock >= MoveTicks || HandCount(npc) == 0) {
				move = Move.None;
				return;
			}
			if (landed) return;
			if (move == Move.Slam && moveClock >= RaiseTicks && Main.npc[slamHand] is { active: true } hand
				&& (hand.Bottom.Y >= Ground(anchor).Y - 14f || moveClock >= RaiseTicks + 14)) {
				landed = true;
				TellAt(npc, hand.Bottom, 20, BossTell.Kind.Impact);
				Ripple(npc, hand);
			}
			else if (move == Move.Clap && moveClock >= ClapTicks + 6) {
				landed = true;
				TellAt(npc, anchor, 20, BossTell.Kind.Clap);
				Skulls(npc, target);
			}
		}

		private static void Ripple(NPC npc, NPC hand) {
			int columns = Main.expertMode ? 5 : 4;
			for (int i = 1; i <= columns; i++)
				for (int side = -1; side <= 1; side += 2) {
					Vector2 from = Ground(new Vector2(hand.Center.X + side * i * 64f, hand.Center.Y - 80f)) - new Vector2(0f, 12f);
					Dart(npc, BossStyles.BoneLob, from, new Vector2(side * 1.1f, -6.5f), 10 + i * 8, Damage);
				}
		}

		private void Skulls(NPC npc, Player target) {
			int count = Main.expertMode ? 6 : 4;
			for (int i = 0; i < count; i++) {
				Vector2 spawn = anchor + (i * MathHelper.TwoPi / count).ToRotationVector2() * 40f;
				Dart(npc, BossDart.Style.Skull, spawn, (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 6f, 24 + i * 12, Damage);
			}
		}

		internal bool HandGoal(NPC hand, out Vector2 goal, out float speed) {
			goal = default;
			speed = 0f;
			if (move == Move.None || Main.GameUpdateCount - lastTick > 3) return false;
			if (move == Move.Sweep) {
				if (hand.whoAmI != slamHand) return false;
				bool drawing = moveClock < SweepWait;
				goal = anchor + new Vector2((drawing ? sweepSide : -sweepSide) * 360f, 0f);
				speed = drawing ? 18f : 30f;
				return true;
			}
			if (move == Move.Slam) {
				if (hand.whoAmI != slamHand) return false;
				bool rising = moveClock < RaiseTicks;
				goal = rising ? anchor + new Vector2(0f, -320f) : Ground(anchor) - new Vector2(0f, 20f);
				// Trembling at the top before it falls.
				if (rising && moveClock > RaiseTicks - 14) goal.X += moveClock % 4 < 2 ? 14f : -14f;
				speed = rising ? 20f : 34f;
				return true;
			}
			// the lower index is the left hand
			bool left = true;
			foreach (NPC other in Main.ActiveNPCs)
				if (other.type == NPCID.SkeletronHand && other.ai[1] == hand.ai[1] && other.whoAmI < hand.whoAmI) left = false;
			bool open = moveClock < ClapTicks;
			goal = anchor + new Vector2((left ? -1f : 1f) * (open ? 170f : 10f), 0f);
			speed = open ? 18f : 30f;
			return true;
		}
	}

	// Hands are NPCs with their own AI that runs after the head's, so the override has to live on the hand.
	public class SkeletronHandPuppet : GlobalNPC
	{
		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.SkeletronHand;

		public override void PostAI(NPC npc) {
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			int index = (int)npc.ai[1];
			if (index < 0 || index >= Main.maxNPCs) return;
			NPC head = Main.npc[index];
			if (!head.active || head.type != NPCID.SkeletronHead || !head.TryGetGlobalNPC(out SkeletronPatterns patterns)
				|| !patterns.HandGoal(npc, out Vector2 goal, out float speed))
				return;
			Vector2 toGoal = goal - npc.Center;
			npc.velocity = toGoal.Length() > speed ? toGoal.SafeNormalize(Vector2.Zero) * speed : toGoal * 0.5f;
			if (Main.GameUpdateCount % 2 == 0) npc.netUpdate = true;
		}
	}
}
