using System.Collections.Generic;
using Terraria;
using Terraria.Localization;

namespace Wispbound.Common.Lore;

// The comments live in Mods.Wispbound.Lore.<who>.S<stage>.<n>, numbered from 1.
internal static class LoreLines
{
	private static string Key(string who, int stage, int n) => $"Mods.Wispbound.Lore.{who}.S{stage}.{n}";

	private static int Count(string who, int stage) {
		int n = 0;
		while (Language.Exists(Key(who, stage, n + 1))) n++;
		return n;
	}

	// The first comment of the newest stage after the last one told, if that stage has any.
	public static string Fresh(string who, int told, int now) {
		for (int stage = now; stage > told; stage--)
			if (Count(who, stage) > 0) return Language.GetTextValue(Key(who, stage, 1));
		return null;
	}

	// Any comment from the stages reached.
	public static string Any(string who, int now) {
		List<string> keys = new();
		for (int stage = 0; stage <= now; stage++)
			for (int n = 1; n <= Count(who, stage); n++) keys.Add(Key(who, stage, n));
		return keys.Count == 0 ? null : Language.GetTextValue(keys[Main.rand.Next(keys.Count)]);
	}
}
