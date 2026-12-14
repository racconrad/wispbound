using System.IO;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Underworld;

// Set by /barrier for testing. Null follows the normal progression; it is not saved with the world.
public class InfernalSealOverride : ModSystem
{
	public static bool? Forced;

	public override void ClearWorld() => Forced = null;

	public override void NetSend(BinaryWriter writer) => writer.Write((byte)(Forced is null ? 0 : Forced.Value ? 1 : 2));

	public override void NetReceive(BinaryReader reader) {
		byte state = reader.ReadByte();
		Forced = state == 0 ? null : state == 1;
	}
}
