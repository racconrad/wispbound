using System;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Swords;

// Where the player is in the combo: two cuts and a finisher, each finisher unharmed a little stronger.
public class SwordPlayer : ModPlayer
{
	private int beat, sword, streak;
	private uint last;

	internal bool Finishing => beat == 2;

	internal float Bonus => SwordRules.Finisher + SwordRules.PerStreak * streak;

	internal void Swing(Item item) {
		// A pause or another blade starts the combo over.
		bool chained = item.type == sword && Main.GameUpdateCount - last <= (uint)Math.Max(60, (int)(item.useAnimation * SwordRules.FinisherTime) + 30);
		if (chained && Finishing) streak = Math.Min(SwordRules.MaxStreak, streak + 1);
		beat = chained ? (beat + 1) % 3 : 0;
		sword = item.type;
		last = Main.GameUpdateCount;
	}

	public override void OnHurt(Player.HurtInfo info) => streak = 0;
}
