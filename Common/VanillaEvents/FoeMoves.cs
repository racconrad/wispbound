using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.VanillaEvents;

// One extra move for an event's creatures, on top of their own AI, each kind with its own. Decided on the server;
// every strike is announced by a gathering glow or by a ring where the shot is about to leave.
public abstract class FoeMoves : GlobalNPC
{
	// All creatures take turns, so a crowd does not become a wall of shots.
	private const int Turn = 30;

	private static uint spoke;

	// Ticks until the next move, and ticks left of one that unfolds over time, aimed at Mark.
	protected int Clock, Left;
	protected Vector2 Mark;
	// Synced: a faster step, a shield, and whatever lasting state a move needs on every screen.
	protected int Haste, Ward, State;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => Knows(entity.type);

	// Fresh arrivals wait, each a different while.
	public override void OnSpawn(NPC npc, IEntitySource source) => Clock = Main.rand.Next(120, 360);

	public override void PostAI(NPC npc) {
		if (Haste > 0) {
			Haste--;
			// Part of each step is taken twice, so it works over any AI.
			Vector2 extra = npc.velocity * 0.45f;
			npc.position += npc.noTileCollide ? extra : Collision.TileCollision(npc.position, extra, npc.width, npc.height);
		}
		if (Ward > 0) Ward--;
		if (State > 0) State--;
		Show(npc);
		if (Main.netMode == NetmodeID.MultiplayerClient || !Fighting) return;
		Player target = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
		if (!target.active || target.dead) return;
		if (Left > 0) {
			Carry(npc, --Left);
			return;
		}
		if (Clock > 0) {
			Clock--;
			return;
		}
		if (Main.GameUpdateCount - spoke < Turn || npc.Distance(target.Center) > Sight) return;
		if (Begin(npc, target)) spoke = Main.GameUpdateCount;
	}

	protected abstract bool Knows(int type);

	protected abstract bool Fighting { get; }

	// Base damage of this creature's shots, before the game's difficulty factor.
	protected abstract int Damage(NPC npc);

	protected virtual float Sight => 700f;

	// False leaves the clock at zero, to try again when the chance is better.
	protected virtual bool Begin(NPC npc, Player target) => false;

	// `ticks` is what remains of the move after this one.
	protected virtual void Carry(NPC npc, int ticks) { }

	// What a lasting state does on this screen.
	protected virtual void Show(NPC npc) { }

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (Ward > 0) modifiers.FinalDamage *= 0.6f;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) {
		binaryWriter.Write((short)Haste);
		binaryWriter.Write((short)Ward);
		binaryWriter.Write((short)State);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		Haste = binaryReader.ReadInt16();
		Ward = binaryReader.ReadInt16();
		State = binaryReader.ReadInt16();
	}

	protected void Shot(NPC npc, int sprite, Vector2 at, Vector2 velocity, int delay, Flight flight = Flight.Straight) =>
		FoeShot.Spawn(npc, sprite, at, velocity, delay, flight, Damage(npc));

	protected static void Announce(NPC npc, int ticks, int kind = BossTell.Kind.Aim) => BossPatternNPC.Tell(npc, ticks, kind);

	protected static Vector2 Toward(Vector2 from, Vector2 to) => BossPatternNPC.Toward(from, to);

	protected static Vector2 Lob(Vector2 from, Vector2 to, float ticks) => BossPatternNPC.Lob(from, to, ticks, 0.2f);

	protected static Vector2 Ground(Vector2 from) => BossPatternNPC.Ground(from);

	protected static void Vanish(NPC npc, int count = 14) {
		if (Main.dedServ) return;
		for (int i = 0; i < count; i++)
			Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width, npc.height), DustID.Smoke, Vector2.Zero, 100, default, 1.6f).noGravity = true;
	}
}
