using Terraria.ModLoader;

namespace Wispbound.Common.Commands;

// /event <name>: switches an event or a world phase on or off.
public class EventCommand : DevCommand
{
	public override string Command => "event";
	public override string Usage => "/event <name>";
	public override string Description => Text("EventDescription");

	protected override void Run(CommandCaller caller, string[] args) {
		string name = args.Length > 0 ? args[0].ToLowerInvariant() : "";
		if (!EventCatalog.Entries.TryGetValue(name, out EventCatalog.Entry entry)) {
			caller.Reply(Text("EventUsage", string.Join(", ", EventCatalog.Entries.Keys)));
			return;
		}
		entry.Set(!entry.Get());
		// The state is read back: the game may refuse, for instance an invasion against a fresh character.
		caller.Reply(Text("EventState", name, Text(entry.Get() ? "On" : "Off")));
	}
}
