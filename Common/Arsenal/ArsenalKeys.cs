using Terraria.ModLoader;

namespace Wispbound.Common.Arsenal;

public class ArsenalKeys : ModSystem
{
	internal static ModKeybind Reload { get; private set; }

	public override void Load() => Reload = KeybindLoader.RegisterKeybind(Mod, "Reload", "R");

	public override void Unload() => Reload = null;
}
