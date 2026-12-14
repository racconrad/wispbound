using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Town.Routines;

/// <summary>
/// Gives an idle townsperson something to do: walk to it, use it for a while, and hand them back to the game.
/// The server decides; clients only show it.
/// </summary>
public class TownRoutine : GlobalNPC
{
	private const float PlayerNear = 1600f, FoeNear = 15 * 16f;

	private int current = -1, wait, time, age;
	private bool walking, holding;
	private TownWalker walker;
	private Spot spot;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
		lateInstantiation && npc.townNPC && npc.type != NPCID.OldMan;

	internal bool Busy => current >= 0;

	public override void SetDefaults(NPC npc) => wait = Main.rand.Next(200, 900);

	public override bool PreAI(NPC npc) {
		if (!Neighbours.TryGet(npc.type, out _)) return true;
		bool host = Main.netMode != NetmodeID.MultiplayerClient;
		if (host) {
			if (current < 0 && --wait <= 0) Start(npc);
			else if (current >= 0 && Interrupted(npc)) Stop(npc);
			else if (current >= 0) Run(npc);
		}
		if (current < 0) {
			Release(npc);
			return true;
		}
		bool lying = !walking && Activities.All[current].Where == Place.Bed;
		npc.noGravity = npc.noTileCollide = walking || lying;
		// The head goes to the pillow, face up.
		npc.rotation = lying ? -MathHelper.PiOver2 * npc.direction : 0f;
		holding = true;
		return false;
	}

	private void Release(NPC npc) {
		if (!holding) return;
		npc.noGravity = npc.noTileCollide = holding = false;
		npc.rotation = 0f;
	}

	private void Start(NPC npc) {
		wait = Main.rand.Next(240, 600);
		if (npc.velocity.Y != 0f || npc.ai[0] is not (0f or 1f or 5f) || Danger(npc)) return;
		if (!Main.player[Player.FindClosest(npc.position, npc.width, npc.height)].Hitbox.Center.ToVector2().WithinRange(npc.Center, PlayerNear)) return;
		if (!TownPlan.TryPick(npc, out int activity, out spot, out walker)) return;
		current = activity;
		age = 0;
		walking = walker != null;
		npc.ai[0] = npc.ai[1] = 0f;
		npc.velocity.X = 0f;
		if (!walking) Arrive(npc);
		npc.netUpdate = true;
	}

	private void Run(NPC npc) {
		age++;
		if (walking) {
			if (walker.Step(npc, out bool arrived)) {
				if (age % 10 == 0) npc.netUpdate = true;
				// A route that takes this long has gone wrong.
				if (age > 2400) Stop(npc);
			}
			else if (arrived) Arrive(npc);
			else Stop(npc);
			return;
		}
		Activity activity = Activities.All[current];
		// A sleeper has no gravity, so a broken bed has to wake them.
		if (activity.Where == Place.Bed && !TownSpots.Matches(activity.Tiles, spot.X, spot.Y)) {
			Stop(npc);
			return;
		}
		npc.velocity.X = 0f;
		if (activity.Where == Place.Here) Fidget(npc);
		int beat = current == Activities.Sleep ? 150 : 360;
		if (age % beat == 30) {
			int emote = activity.Emote >= 0 ? activity.Emote
				: Neighbours.TryGet(npc.type, out Neighbour who) ? who.Solo : EmoteID.EmoteNote;
			EmoteBubble.NewBubble(emote, new WorldUIAnchor(npc), 100);
		}
		if (--time <= 0) Stop(npc);
	}

	private void Arrive(NPC npc) {
		walking = false;
		walker?.Close();
		npc.velocity = Vector2.Zero;
		age = 0;
		time = current == Activities.Sleep ? Main.rand.Next(2400, 4800) : current == Activities.GoHome ? 1 : Main.rand.Next(480, 1100);
		npc.direction = npc.spriteDirection = spot.Facing;
		if (current == Activities.Sleep) npc.Bottom = new Vector2(spot.Focus, (spot.Y + 1) * 16f);
		npc.netUpdate = true;
	}

	private void Fidget(NPC npc) {
		if (current == Activities.Stretch && age % 45 == 0 && npc.velocity.Y == 0f) npc.velocity.Y = -3.5f;
		if (age % 90 == 0) npc.direction = npc.spriteDirection = -npc.direction;
	}

	private void Stop(NPC npc) {
		walker?.Close();
		walker = null;
		current = -1;
		walking = false;
		wait = Main.rand.Next(360, 1100);
		npc.velocity.X = 0f;
		npc.ai[0] = 0f;
		npc.ai[1] = 120f;
		npc.netUpdate = true;
	}

	private static bool Interrupted(NPC npc) => npc.justHit || Danger(npc) || Neighbours.TalkedTo(npc);

	private static bool Danger(NPC npc) {
		if (Main.bloodMoon || Main.eclipse || Main.invasionType > 0) return true;
		foreach (NPC other in Main.ActiveNPCs)
			if (!other.friendly && other.damage > 0 && other.lifeMax > 5 && other.Center.WithinRange(npc.Center, FoeNear))
				return true;
		return false;
	}

	public override void PostAI(NPC npc) {
		if (current < 0 || walking || Main.dedServ) return;
		TownProps.Sparkle(npc, Activities.All[current]);
		TownSounds.Play(npc, current);
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (current >= 0 && !walking && !npc.IsABestiaryIconDummy)
			TownProps.DrawHeld(npc, Activities.All[current], spriteBatch, screenPos, drawColor);
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
		writer.Write((sbyte)current);
		bits.WriteBit(walking);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) {
		current = reader.ReadSByte();
		walking = bits.ReadBit();
	}
}
