using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Common.Commands
{
	public class VeilCommand : ModCommand
	{
		public override CommandType Type => CommandType.World;
		public override string Command => "veil";
		public override string Usage => "/veil";
		public override string Description => Language.GetTextValue("Mods.Wispbound.Commands.VeilDescription");

		public override void Action(CommandCaller caller, string input, string[] args) {
			SpiritVeilSystem.SetActive(!SpiritVeilSystem.VeilActive);
		}
	}
}
