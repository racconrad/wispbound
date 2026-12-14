using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ModLoader;
using Wispbound.Common.Moon.Ui;

namespace Wispbound.Common.Moon;

// What a released moon leaves on its wielder, and the memory some of them draw on.
public partial class MoonPowers : ModPlayer
{
	internal const int Gap = 60 * 2, DashTicks = 20;
	private const int Memory = 60 * 3, Seconds = 4;
	private const float GuardCut = 0.5f;

	internal int Cooldown;
	// Latched from the last equip pass, so it reads the same wherever in the tick it is asked.
	internal bool Sigil;
	private bool wearing;
	private readonly int[] timers = new int[9];
	private readonly MoonStyle[] styles = new MoonStyle[9];
	private readonly int[] recent = new int[Seconds];
	private readonly Vector2[] trail = new Vector2[Memory];
	private readonly int[] lives = new int[Memory];
	private uint second;
	private int head, count;
	private Vector2 dash;

	internal static int Duration(Blessing kind) => kind switch {
		Blessing.Harvest or Blessing.Reverie => 360,
		Blessing.Edge => 480,
		Blessing.Eclipse => 120,
		Blessing.Guard => 300,
		Blessing.Impulse => DashTicks,
		_ => 0
	};

	internal int Left(Blessing kind) => timers[(int)kind];
	private bool Active(Blessing kind) => Left(kind) > 0;
	private bool Active(Blessing kind, MoonStyle style) => Active(kind) && styles[(int)kind] == style;

	// Some moon is still at work.
	internal bool Busy => Array.Exists(timers, left => left > 0);

	internal void Start(Blessing kind, MoonStyle style) {
		timers[(int)kind] = Duration(kind);
		styles[(int)kind] = style;
		if (kind == Blessing.Harvest) ResetHarvest();
	}

	internal void Dash(Vector2 velocity, MoonStyle style) {
		dash = velocity;
		Start(Blessing.Impulse, style);
	}

	// Damage dealt in the last few seconds.
	internal int Recent() {
		Roll();
		int total = 0;
		foreach (int part in recent) total += part;
		return total;
	}

	// Where the wielder was, and with how much life, as far back as is remembered.
	internal bool Remember(out Vector2 position, out int life) {
		int oldest = (head - count + Memory) % Memory;
		(position, life) = (trail[oldest], lives[oldest]);
		return count > 0;
	}

	private void Roll() {
		uint now = Main.GameUpdateCount / 60;
		for (uint s = second + 1; s <= now && s <= second + Seconds; s++) recent[s % Seconds] = 0;
		second = now;
	}

	public override void ProcessTriggers(TriggersSet triggersSet) {
		if (MoonIndicator.Key.JustPressed) MoonReleases.TryRelease(Player);
	}

	internal void WearSigil() => wearing = true;

	public override void ResetEffects() => (Sigil, wearing) = (wearing, false);

	public override void PostUpdate() {
		if (Cooldown > 0) Cooldown--;
		if (heartWait > 0) heartWait--;
		if (Active(Blessing.Reverie, MoonStyle.Magic) && Player.statMana < Player.statManaMax2 && Main.GameUpdateCount % 2 == 0)
			Player.statMana++;
		for (int i = 0; i < timers.Length; i++)
			if (timers[i] > 0) timers[i]--;
		if (Player.dead) {
			count = 0;
			return;
		}
		(trail[head], lives[head]) = (Player.position, Player.statLife);
		head = (head + 1) % Memory;
		count = Math.Min(count + 1, Memory);
	}

	public override void UpdateDead() => Array.Clear(timers);

	public override void PreUpdateMovement() {
		int left = Left(Blessing.Impulse);
		if (left <= 0) return;
		Player.velocity = left > 1 ? dash : dash * 0.35f;
		Player.fallStart = (int)(Player.position.Y / 16f);
	}

	public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable) =>
		Active(Blessing.Eclipse) || Active(Blessing.Impulse);

	public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
		if (Active(Blessing.Guard)) modifiers.FinalDamage *= GuardCut;
	}
}
