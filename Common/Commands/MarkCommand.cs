using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using ResonanceEngine = Wispbound.Common.Resonance.Resonance;

namespace Wispbound.Common.Commands
{
	public class MarkCommand : ModCommand
	{
		public override CommandType Type => CommandType.Chat;
		public override string Command => "mark";
		public override string Usage => "/mark <Haunt|Spore|Shard|Static|Void>";
		public override string Description => Language.GetTextValue("Mods.Wispbound.Commands.MarkDescription");

		public override void Action(CommandCaller caller, string input, string[] args) {
			if (args.Length < 1 || !Enum.TryParse(args[0], true, out Mark mark) || mark is < Mark.Haunt or > Mark.Void) {
				caller.Reply(Language.GetTextValue("Mods.Wispbound.Commands.MarkUsage"));
				return;
			}

			Vector2 origin = Main.MouseWorld;
			NPC closest = FindClosestTarget(origin) ?? FindClosestTarget(caller.Player.Center);
			if (closest == null) {
				caller.Reply(Language.GetTextValue("Mods.Wispbound.Commands.MarkNoTarget"));
				return;
			}

			ResonanceEngine.Apply(closest, mark, caller.Player.whoAmI, 20);
			caller.Reply(Language.GetTextValue("Mods.Wispbound.Commands.MarkApplied", mark.ToString(), closest.FullName),
				ResonanceEngine.ColorFor(mark));
		}

		private static NPC FindClosestTarget(Vector2 origin) {
			NPC closest = null;
			float bestDistance = float.MaxValue;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!ResonanceEngine.CanMark(npc))
					continue;

				float distance = Vector2.DistanceSquared(npc.Center, origin);
				if (distance < bestDistance) {
					bestDistance = distance;
					closest = npc;
				}
			}
			return closest;
		}
	}
}
