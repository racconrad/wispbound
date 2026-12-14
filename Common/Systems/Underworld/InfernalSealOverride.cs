using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Underworld;

// Set by /event barrier for testing. Null follows the normal progression; it is not saved with the world.
public class InfernalSealOverride : ModSystem
{
	public static bool? Forced;

	public override void ClearWorld() => Forced = null;
}
