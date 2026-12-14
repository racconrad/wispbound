using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Underworld;

namespace Wispbound.Common.Commands;

public class BarrierCommand : ModCommand
{
	public override CommandType Type => CommandType.World;
	public override string Command => "barrier";
	public override string Usage => "/barrier";
	public override string Description => Language.GetTextValue("Mods.Wispbound.Commands.BarrierDescription");

	public override void Action(CommandCaller caller, string input, string[] args) {
		InfernalSealOverride.Forced = !InfernalSeal.Holds;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		caller.Reply(Language.GetTextValue("Mods.Wispbound.Commands." + (InfernalSeal.Holds ? "BarrierOn" : "BarrierOff")));
	}
}
