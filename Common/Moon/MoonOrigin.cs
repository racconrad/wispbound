using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Moon;

// What a transmuted item was before the rite. Some results can come from two items, so it is remembered.
public class MoonOrigin : GlobalItem
{
	private string from = "";

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem?.Mod is Wispbound;

	public void Remember(int type) => from = ItemID.Search.GetName(type);

	// The type this item turns back into, or none. Items transmuted before this was kept use the rite's first source.
	public static int Before(Item item) {
		if (item.TryGetGlobalItem(out MoonOrigin origin) && ItemID.Search.TryGetId(origin.from, out int type))
			return type;
		foreach (var (source, rite) in Transmutations.Table)
			if (rite.Result == item.type) return source;
		return ItemID.None;
	}

	public override void SaveData(Item item, TagCompound tag) {
		if (from.Length > 0) tag["moonFrom"] = from;
	}

	public override void LoadData(Item item, TagCompound tag) => from = tag.GetString("moonFrom");

	public override void NetSend(Item item, BinaryWriter writer) => writer.Write(from);

	public override void NetReceive(Item item, BinaryReader reader) => from = reader.ReadString();
}
