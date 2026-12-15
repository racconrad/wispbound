using System.IO;
using Terraria;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Resonance
{
	public partial class ResonanceGlobalNPC
	{
		public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
			bool marked = reactionCooldown > 0 || CountActiveMarks() > 0;
			bits.WriteBit(marked);
			if (marked) {
				writer.Write((short)reactionCooldown);
				writer.Write(tier);
				for (int i = 0; i < MaxSlots; i++) {
					writer.Write((byte)slotMarks[i]); writer.Write((byte)slotClasses[i]); writer.Write((ushort)slotTicks[i]);
				}
			}
			bits.WriteBit(armorShredTicks > 0);
			if (armorShredTicks > 0) { writer.Write((ushort)armorShredTicks); writer.Write((byte)armorShredAmount); }
			bits.WriteBit(rotLifeRegen > 0);
			if (rotLifeRegen > 0) writer.Write(rotTickDamage);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) {
			if (bits.ReadBit()) {
				reactionCooldown = reader.ReadInt16();
				tier = reader.ReadByte();
				for (int i = 0; i < MaxSlots; i++) {
					slotMarks[i] = (Mark)reader.ReadByte(); slotClasses[i] = (HitClass)reader.ReadByte(); slotTicks[i] = reader.ReadUInt16();
				}
			}
			else { reactionCooldown = 0; ClearSlots(); }
			if (bits.ReadBit()) { armorShredTicks = reader.ReadUInt16(); armorShredAmount = reader.ReadByte(); }
			else armorShredTicks = armorShredAmount = 0;
			rotTickDamage = bits.ReadBit() ? reader.ReadInt32() : 0;
			rotLifeRegen = 2 * rotTickDamage;
		}
	}
}
