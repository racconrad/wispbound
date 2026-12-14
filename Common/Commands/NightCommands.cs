using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Commands;

// Start or end a night event, to try it without waiting for the odds.
public class BlueMoonCommand : ModCommand
{
	public override CommandType Type => CommandType.World;
	public override string Command => "lunaazul";
	public override string Usage => "/lunaazul";
	public override string Description => Language.GetTextValue("Mods.Wispbound.Night.CommandDescription");

	public override void Action(CommandCaller caller, string input, string[] args) {
		if (!Main.dayTime) BlueMoon.Set(!BlueMoon.Active);
	}
}

public class StarNightCommand : ModCommand
{
	public override CommandType Type => CommandType.World;
	public override string Command => "estrellas";
	public override string Usage => "/estrellas";
	public override string Description => Language.GetTextValue("Mods.Wispbound.Night.StarCommandDescription");

	public override void Action(CommandCaller caller, string input, string[] args) {
		if (!Main.dayTime) StarNight.Set(!StarNight.Active);
	}
}
