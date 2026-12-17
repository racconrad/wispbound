using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Boss.Keepers;
using Wispbound.Content.Projectiles.Boss.Mire;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

public partial class Librarian
{
	private enum Act { Idle, Step, Shelf, Seal, Volley, Index, Death }

	private const int Recover = 30, DeathTicks = 42, ShelfWarn = 50, VolleyAt = 8;

	// The order is fixed per phase and loops. Steps are the movement between attacks.
	private static readonly Act[][] Scripts = [
		[Act.Step, Act.Shelf, Act.Step, Act.Seal, Act.Step, Act.Volley],
		[Act.Step, Act.Volley, Act.Seal, Act.Step, Act.Shelf, Act.Volley, Act.Step, Act.Seal],
		[Act.Step, Act.Index, Act.Volley, Act.Step, Act.Seal, Act.Shelf, Act.Step, Act.Index],
	];

	// ai2 holds the action and ai1 (Timer) the ticks into it, so clients animate from the same pair.
	private Act Action => (Act)(int)NPC.ai[2];
	private int Books => 6 + Phase * 2;
	// Server only: place in the script and which side the next step lands on.
	private int step;
	private int side = 1;

	private int Length(Act act) => act switch {
		Act.Idle => 50,
		Act.Step => 40,
		Act.Shelf => 120,
		Act.Seal => 110,
		Act.Index => 130,
		Act.Volley => VolleyAt + OrbitBook.Windup + Books * OrbitBook.Spacing + Recover,
		_ => int.MaxValue,
	};

	protected override void PhaseChanged(int phase) => step = 0;

	private void Begin(Act next) {
		NPC.ai[2] = (float)next;
		Timer = 0;
		NPC.netUpdate = true;
	}

	public override void AI() {
		if (Action == Act.Death) {
			Die();
			return;
		}
		base.AI();
		if (!Main.dedServ) Pages();
		if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.HasValidTarget || Target.dead) return;
		if (NPC.dontTakeDamage) {
			if (Action != Act.Idle) Begin(Act.Idle);
			return;
		}
		if (Timer >= Length(Action)) {
			Act[] script = Scripts[Phase];
			Begin(script[step++ % script.Length]);
			return;
		}
		Run(Action, (int)Timer);
	}

	private void Die() {
		NPC.dontTakeDamage = true;
		NPC.velocity *= 0.9f;
		Timer++;
		if (!Main.dedServ) Pages();
		if (Timer < DeathTicks || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.life = 0;
		NPC.checkDead();
	}

	private void Run(Act act, int t) {
		switch (act) {
			case Act.Step when t == 18:
				side = -side;
				NPC.Center = Target.Center + new Vector2(side * 280f, -230f);
				NPC.velocity = Vector2.Zero;
				NPC.netUpdate = true;
				break;
			// The light attack between set pieces: a few pages flung from where it lands.
			case Act.Step when t == 30:
				Fling();
				break;
			case Act.Shelf when t == 24:
				int gap = Main.rand.NextBool() ? 1 : -1;
				Shelves(Phase == 0 ? [gap, -2 * gap] : [gap]);
				break;
			case Act.Seal when t == 22: Seal(0f, Phase == 0 ? 60 : 45); break;
			case Act.Index when t == 22:
				Seal(-130f, ShelfWarn);
				Seal(130f, ShelfWarn);
				Shelves([0]);
				break;
			case Act.Volley when t == VolleyAt:
				for (int i = 0; i < Books; i++) Spawn<OrbitBook>(NPC.Center, Vector2.Zero, 50, NPC.whoAmI, i + Books * 0.01f);
				break;
		}
	}

	private void Fling() {
		int count = Phase == 0 ? 2 : 3;
		Vector2 forward = NPC.DirectionTo(Target.Center);
		for (int i = 0; i < count; i++) {
			Vector2 dir = forward.RotatedBy((i - (count - 1) * 0.5f) * 0.2f);
			BossPatternNPC.Dart(NPC, BossStyles.Paper, NPC.Center + dir * 40f, dir * 9f, 24, 50);
		}
	}

	// A row of shelf marks around the player, one per slot except the gaps (slot 0 is under the player).
	private void Shelves(int[] gaps) {
		for (int slot = -3; slot <= 3; slot++) {
			if (Array.IndexOf(gaps, slot) >= 0) continue;
			Vector2 floor = Floor(Target.Center + new Vector2(slot * 84f, 0f));
			Spawn<FallingShelf>(floor - new Vector2(0f, MireMath.Headroom(floor, 560f)), Vector2.Zero, 70, ShelfWarn);
		}
	}

	// The seal sits on the floor (half its height above the tile top) so a player standing there overlaps it.
	private void Seal(float dx, int warn) =>
		Spawn<SilenceSeal>(Floor(Target.Center + new Vector2(dx, 0f)) - new Vector2(0f, 13f), Vector2.Zero, 60, warn);
}
