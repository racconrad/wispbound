using Terraria.ModLoader;

namespace Wispbound.Common.Resonance;

public class ResonanceKeys : ModSystem
{
	internal static ModKeybind Guide { get; private set; }

	public override void Load() => Guide = KeybindLoader.RegisterKeybind(Mod, "ResonanceGuide", "LeftShift");

	public override void Unload() => Guide = null;

	internal static string Bound => Guide.GetAssignedKeys() is { Count: > 0 } keys ? keys[0] : "?";
}
