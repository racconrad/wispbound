using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Boss.Keepers;
using Wispbound.Content.Projectiles.Boss.Mire;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

public partial class ChainedCustodian
{
	private enum Act { Idle, Yank, Toll, Call, CallToll, Leap, Shackle, Arc, Flick, Death }

	// Ticks into an action at which it does its work; before that it telegraphs.
	private const int RainAt = 40, TollAt = 20, MarkAt = 12, ChainAt = 28, PullTicks = 70, DeathTicks = 48, FlareAt = 66, FlickAt = 24;
	// The leap: crouch, arc up (Leap), drop (Drop), land on ImpactAt, then settle.
	private const int Leap = 36, Drop = 14, ImpactAt = SlamMark.Ticks, Crouch = ImpactAt - Leap - Drop;

	// The order is fixed per phase and loops. Flick is the light throw that keeps pressure between the set pieces.
	private static readonly Act[][] Scripts = [
		[Act.Yank, Act.Flick, Act.Toll, Act.Yank, Act.Flick, Act.Call],
		[Act.Leap, Act.Toll, Act.Flick, Act.Shackle, Act.Leap, Act.Flick, Act.Shackle, Act.Toll],
		[Act.Leap, Act.Flick, Act.Leap, Act.CallToll, Act.Flick, Act.Arc],
	];

	// ai2 holds the action (plus 100 per argument) and ai1 (Timer) the ticks into it, so clients animate from the same pair.
	private Act Action => (Act)((int)NPC.ai[2] % 100);
	private int Arg => (int)NPC.ai[2] / 100;
	// Server only: place in the script, and where the current leap starts, peaks and lands.
	private int step;
	private Vector2 slamFrom, slamAbove, slamMark;

	private int Rings => Phase == 0 ? 2 : 3;
	private int Spacing => Phase == 0 ? 40 : 28;
	// Later phases toll faster.
	private int Spread => Phase == 0 ? 80 : 56;

	private int Length(Act act) => act switch {
		Act.Idle => 40,
		Act.Yank => 110,
		Act.Toll => TollAt + 24 + Spacing * (Rings - 1) + Spread + 10,
		Act.Call => 120,
		Act.CallToll => 130,
		Act.Leap => ImpactAt + 44,
		Act.Shackle => 130,
		Act.Arc => 170,
		Act.Flick => FlickAt + 40,
		_ => int.MaxValue,
	};

	protected override void PhaseChanged(int phase) => step = 0;

	private void Begin(Act next, int arg = 0) {
		NPC.ai[2] = (float)next + 100 * arg;
		Timer = 0;
		NPC.netUpdate = true;
	}

	public override void AI() {
		if (Action == Act.Death) {
			Die();
			return;
		}
		base.AI();
		if (!Main.dedServ) Effects();
		if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.HasValidTarget || Target.dead) return;
		if (NPC.dontTakeDamage) {
			if (Action != Act.Idle) Begin(Act.Idle);
			return;
		}
		if (Timer >= Length(Action)) {
			Act next = Scripts[Phase][step++ % Scripts[Phase].Length];
			Begin(next, next == Act.Yank ? PullSlot() : 0);
			return;
		}
		Run(Action, (int)Timer);
	}

	private void Die() {
		NPC.dontTakeDamage = true;
		NPC.velocity *= 0.9f;
		Timer++;
		if (Timer < DeathTicks || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.life = 0;
		NPC.checkDead();
	}

	// The standing anchor closest to the player, as slot + 1; 0 when none stand.
	private int PullSlot() {
		CustodianAnchor best = null;
		foreach (CustodianAnchor anchor in Anchors())
			if (!anchor.Breaking && (best == null || anchor.NPC.Distance(Target.Center) < best.NPC.Distance(Target.Center))) best = anchor;
		return best == null ? 0 : best.Slot + 1;
	}

	private void Run(Act act, int t) {
		switch (act) {
			case Act.Yank when t == RainAt: Rain(); break;
			case Act.Toll when t == TollAt: Toll(); break;
			case Act.Call when t == MarkAt: Call(4); break;
			case Act.CallToll when t == MarkAt:
				Call(6);
				Toll();
				break;
			case Act.Shackle when t == ChainAt:
				Spawn<Shackle>(Target.Center, Vector2.Zero, 65, 0f, (NPC.Center - Target.Center).ToRotation());
				break;
			case Act.Arc when t == ChainAt:
				Spawn<ChainArc>(NPC.Center, Vector2.Zero, 70, NPC.whoAmI, 170f);
				Spawn<ChainArc>(NPC.Center, Vector2.Zero, 70, NPC.whoAmI, -300f);
				break;
			case Act.Leap: Jump(t); break;
			case Act.Flick when t == FlickAt: Flick(); break;
		}
	}

	// Chunks of floor tossed on lobs that land around the player at different moments.
	private void Flick() {
		int count = Phase == 0 ? 2 : 3;
		for (int i = 0; i < count; i++) {
			float ticks = 34f + i * 8f;
			Vector2 to = Target.Center + new Vector2((i - (count - 1) * 0.5f) * 70f, 0f) - NPC.Center;
			Vector2 velocity = new(MathHelper.Clamp(to.X / ticks, -12f, 12f), to.Y / ticks - 0.5f * Rubble.Gravity * ticks);
			Spawn<Rubble>(NPC.Center, velocity, 60);
		}
	}

	// Iron links fall in a cluster around the player, from as high as the ceiling allows.
	private void Rain() {
		for (int i = 0; i < 5; i++) {
			Vector2 floor = Floor(Target.Center + new Vector2((i - 2) * 110f + Main.rand.NextFloat(-30f, 30f), 0f));
			Spawn<IronLink>(floor - new Vector2(0f, MireMath.Headroom(floor, 520f)), Vector2.Zero, 65);
		}
	}

	// Rings spread from the bell; each gap sits 2.1 rad further round, the first one toward the player.
	private void Toll() {
		float gap = (Target.Center - NPC.Center).ToRotation();
		for (int i = 0; i < Rings; i++) Spawn<BellToll>(NPC.Center, Vector2.Zero, 60, i * Spacing, gap + i * 2.1f, Spread);
	}

	// Marks on the floor around the player, each with a prisoner about to rise.
	private void Call(int count) {
		for (int i = 0; i < count; i++) {
			float dx = (i % 2 == 0 ? 1 : -1) * (120f + i / 2 * 150f);
			Spawn<Prisoner>(Floor(Target.Center + new Vector2(dx, 0f)) - new Vector2(0f, 32f), Vector2.Zero, 50);
		}
	}

	// Crouches, rises on an arc to above the mark, then drops onto it. Velocity carries the boss so clients follow it.
	private void Jump(int t) {
		if (t == 1) {
			slamMark = Floor(Target.Center);
			slamFrom = NPC.Center;
			slamAbove = slamMark - new Vector2(0f, 200f);
			Spawn<SlamMark>(slamMark, Vector2.Zero, 0);
		}
		int s = t - Crouch;
		if (s <= 0) {
			NPC.velocity *= 0.8f;
			return;
		}
		if (s > Leap + Drop) return;
		Vector2 want;
		if (s <= Leap) {
			float p = s / (float)Leap;
			want = Vector2.Lerp(slamFrom, slamAbove, p * p * (3f - 2f * p)) - new Vector2(0f, 120f * MathF.Sin(MathHelper.Pi * p));
		}
		else {
			float p = (s - Leap) / (float)Drop;
			want = Vector2.Lerp(slamAbove, slamMark - new Vector2(0f, 62f), p * p);
		}
		NPC.velocity = want - NPC.Center;
		if (s % 4 == 0) NPC.netUpdate = true;
		if (s < Leap + Drop) return;
		for (int i = 0; i < 7; i++) Spawn<Rubble>(slamMark - new Vector2(0f, 40f), new Vector2((i - 3) * 2.2f, -9f - Main.rand.NextFloat(3f)), 75);
		NPC.velocity = Vector2.Zero;
		NPC.netUpdate = true;
	}
}
