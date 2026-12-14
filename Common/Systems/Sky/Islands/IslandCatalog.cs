using System;
using Wispbound.Common.Systems.Sky.Islands.Designs;

namespace Wispbound.Common.Systems.Sky.Islands;

internal enum IslandTheme : byte { Sun, Moon, Nest, Bell, Temple, Pond, Rot }

internal static class IslandCatalog
{
	/// <summary>Large islands a world picks from; a new design only needs a line here.</summary>
	public static readonly (IslandTheme Theme, Func<Random, IslandPlan> Build)[] Large = {
		(IslandTheme.Sun, Observatory.Build),
		(IslandTheme.Moon, MoonGarden.Build),
		(IslandTheme.Nest, IriyNest.Build),
		(IslandTheme.Bell, BellTower.Build),
	};

	public const int LargePerWorld = 2;
}
