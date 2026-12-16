using System;

namespace Wispbound.Common.Larp;

internal enum LarpClass { None, Warrior, Ranger, Mage, Summoner }

internal static class LarpRules
{
	public const string Seed = "IAmLarping";

	public static bool IsSeed(string text) => string.Equals(text?.Trim(), Seed, StringComparison.OrdinalIgnoreCase);

	// Whips and summon hybrids also count as other classes: summoning wins.
	public static LarpClass Of(bool summon, bool magic, bool ranged, bool melee) =>
		summon ? LarpClass.Summoner : magic ? LarpClass.Mage : ranged ? LarpClass.Ranger : melee ? LarpClass.Warrior : LarpClass.None;
}
