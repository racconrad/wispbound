using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Legends;

// What the wielder remembers between blows.
public class LegendPlayer : ModPlayer
{
	private const int MaxStacks = 5;

	private int streakTarget = -1, streak, swings;

	internal int Marked = -1;
	internal int LastHit = -1;
	internal uint LastHitAt;
	// Night's Edge: each kill by its shadow makes the next one reach further.
	internal int Shadows;

	internal void Hit(NPC target) {
		LastHit = target.whoAmI;
		LastHitAt = Main.GameUpdateCount;
	}

	// True on the third blow in a row on the same enemy.
	internal bool Third(NPC target) {
		streak = target.whoAmI == streakTarget ? streak + 1 : 1;
		streakTarget = target.whoAmI;
		if (streak < 3) return false;
		streak = 0;
		return true;
	}

	internal bool ThirdSwing() => ++swings % 3 == 0;

	private int tallyType, tally;
	internal uint BloomAt;

	// Counts hits or shots of the weapon in hand; the count starts over when the weapon changes.
	internal int Tally(int type) {
		if (type != tallyType) (tallyType, tally) = (type, 0);
		return ++tally;
	}

	internal void Claimed() => Shadows = Math.Min(MaxStacks, Shadows + 1);

	public override void OnHurt(Player.HurtInfo info) => Shadows = 0;
}
