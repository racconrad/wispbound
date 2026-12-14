using System.Collections.Generic;
using System.Threading;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems;

// Closes world creation with the Priestess's blessing and the moonfall. Systems load by full name, so this one
// appends its passes after the other systems that append theirs.
public class WorldBlessing : ModSystem
{
	private const int Steps = 25, StepMs = 100;

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		tasks.Add(new PassLegacy("Wispbound Moon Blessing", (progress, _) => Show(progress, "MoonBlessing")));
		tasks.Add(new PassLegacy("Wispbound Moon Fall", (progress, _) => Show(progress, "MoonFall")));
	}

	private static void Show(GenerationProgress progress, string key) {
		progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen." + key);
		// The pass does no work, so it waits long enough to be read.
		for (int step = 1; step <= Steps; step++) {
			progress.Set(step / (double)Steps);
			Thread.Sleep(StepMs);
		}
	}
}
