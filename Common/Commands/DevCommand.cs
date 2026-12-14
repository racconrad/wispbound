using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Commands;

// Testing tools change world state, so they only answer a character named "test" playing alone.
public abstract class DevCommand : ModCommand
{
	private const string Tester = "test";

	public override CommandType Type => CommandType.Chat;

	public sealed override void Action(CommandCaller caller, string input, string[] args) {
		if (Main.netMode != NetmodeID.SinglePlayer || !caller.Player.name.Equals(Tester, StringComparison.OrdinalIgnoreCase)) {
			caller.Reply(Text("DevOnly"));
			return;
		}
		Run(caller, args);
	}

	protected abstract void Run(CommandCaller caller, string[] args);

	protected static string Text(string key, params object[] values) => Language.GetTextValue("Mods.Wispbound.Commands." + key, values);
}
