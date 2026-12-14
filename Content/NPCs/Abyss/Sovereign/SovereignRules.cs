using System;

namespace Wispbound.Content.NPCs.Abyss;

// Hand: Slam, Swat, Grab, Point, Rake. Sword: Volley, Stab, Sweep. Body (helmet and pauldrons): Gaze, Haunt.
internal enum Move : byte { Rest, Slam, Swat, Grab, Volley, Stab, Sweep, Gaze, Haunt, Point, Rake }

internal enum PieceKind : byte { Helmet, ShoulderL, ShoulderR, Skirt, Sword, Gauntlet }

// Core = true: a piece that owns part of this step is gone, so the chest answers in its place.
internal readonly record struct Step(Move Hand, Move Sword, int Ticks, bool Core = false, Move Body = Move.Rest);

// The fight is a fixed dance, not a random pick. Pure rules, no Terraria types: so they can be tested outside the game.
internal static class SovereignRules
{
	// The armour rebuilds itself slowly: the chest first, the helmet last, then the eyes light up.
	public const int AssemblyTicks = 560;
	public const int ChestForm = 110;
	public const int EyesTick = 490;
	public const int Intact = 0, Worn = 1, Broken = 2;
	public const int VolleyShots = 3;
	public const int HauntShots = 4;
	private const int PieceForm = 100;
	private static readonly int[] ArrivalDelay = { 380, 190, 230, 90, 330, 280 };

	private static readonly Step[][] Dances = {
		// Stage 0: one piece at a time, long rests between.
		[new(Move.Slam, Move.Rest, 300), Rest(110), new(Move.Rest, Move.Volley, 320), Rest(100),
			new(Move.Swat, Move.Rest, 340), Rest(100), new(Move.Rest, Move.Stab, 330), Rest(130)],
		// Stage 1: the helmet gazes, the hand grabs, the sword sweeps, and the first duet appears.
		[new(Move.Slam, Move.Rest, 280), new(Move.Rest, Move.Rest, 270, Body: Move.Gaze), new(Move.Rest, Move.Volley, 300),
			new(Move.Grab, Move.Rest, 320), new(Move.Point, Move.Rest, 290), new(Move.Rest, Move.Sweep, 300), new(Move.Slam, Move.Volley, 320), Rest(100)],
		// Stage 2: pairs and trios strike together, the pauldrons call specters, rests are brief.
		[new(Move.Slam, Move.Sweep, 320), new(Move.Rest, Move.Rest, 320, Body: Move.Haunt), new(Move.Swat, Move.Volley, 330),
			new(Move.Rake, Move.Stab, 340, Body: Move.Gaze), new(Move.Point, Move.Sweep, 320), new(Move.Grab, Move.Volley, 340),
			new(Move.Slam, Move.Rest, 340, Body: Move.Haunt), Rest(70)],
	};

	public static int Stages => Dances.Length;

	private static Step Rest(int ticks) => new(Move.Rest, Move.Rest, ticks);

	// Chest and head alone: the chest's nova and the helmet's gaze take turns.
	public static Step LastStand(int counter) => counter % 2 == 0
		? new Step(Move.Rest, Move.Rest, 330, true)
		: new Step(Move.Rest, Move.Rest, 270, Body: Move.Gaze);

	public static int DamageState(int life, int lifeMax) {
		float fraction = lifeMax <= 0 ? 0f : (float)life / lifeMax;
		return fraction > 0.66f ? Intact : fraction > 0.33f ? Worn : Broken;
	}

	// The chest takes little damage while pieces live, so a player who breaks the armour first still advances the fight.
	public static int Stage(int life, int lifeMax, int piecesLost = 0) =>
		Math.Max(DamageState(life, lifeMax), piecesLost >= 4 ? 2 : piecesLost >= 2 ? 1 : 0);

	public static int DanceLength(int stage) => Dances[stage].Length;

	public static Step At(int stage, int index) => Dances[stage][index % Dances[stage].Length];

	// A missing piece turns its half of the step into the chest's own attack.
	public static Step Resolve(Step step, bool hand, bool sword, bool head = true, bool shoulders = true) {
		bool bodyLost = step.Body == Move.Gaze && !head || step.Body == Move.Haunt && !shoulders;
		bool lost = step.Hand != Move.Rest && !hand || step.Sword != Move.Rest && !sword || bodyLost;
		return new Step(hand ? step.Hand : Move.Rest, sword ? step.Sword : Move.Rest, step.Ticks, lost,
			bodyLost ? Move.Rest : step.Body);
	}

	// The tick at which a move picks the spot it will strike, and the tick it lands. Long gaps give the player time to read it.
	public static int LockTick(Move move, int ticks) => (int)(ticks * move switch {
		Move.Slam => 0.42f, Move.Swat => 0.58f, Move.Stab => 0.34f, Move.Grab => 0.36f, Move.Sweep => 0.42f,
		Move.Gaze => 0.50f, Move.Point => 0.40f, Move.Rake => 0.36f, _ => 0f });

	public static int ImpactTick(Move move, int ticks) => (int)(ticks * move switch {
		Move.Slam => 0.56f, Move.Swat => 0.68f, Move.Stab => 0.48f, Move.Grab => 0.52f, Move.Sweep => 0.56f,
		Move.Gaze => 0.70f, Move.Point => 0.56f, Move.Rake => 0.50f, _ => 0f });

	public static int VolleyTick(int ticks, int shot) => (int)(ticks * (0.30f + 0.22f * shot));

	public static int HauntTick(int ticks, int shot) => (int)(ticks * (0.28f + 0.16f * shot));

	// 0 while a piece has not started to form, 1 once it has settled into place.
	public static float Arrival(PieceKind kind, int timer) {
		float t = Math.Clamp((timer - ArrivalDelay[(int)kind]) / (float)PieceForm, 0f, 1f);
		return t * t * (3f - 2f * t);
	}

	public static float ChestArrival(int timer) => Math.Clamp(timer / (float)ChestForm, 0f, 1f);
}
