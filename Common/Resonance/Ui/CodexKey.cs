using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance.Ui
{
	public class CodexKey : ModPlayer
	{
		private static ModKeybind toggle;

		public override void Load() => toggle = KeybindLoader.RegisterKeybind(Mod, "ResonanceCodex", "K");

		public override void Unload() => toggle = null;

		public override void ProcessTriggers(TriggersSet triggersSet) {
			if (toggle.JustPressed) CodexSystem.Toggle();
		}

		public static string Bound() {
			var keys = Main.dedServ ? null : toggle?.GetAssignedKeys();
			return keys is { Count: > 0 } ? keys[0] : ResonanceGuide.Text("Codex.Unbound");
		}
	}
}
