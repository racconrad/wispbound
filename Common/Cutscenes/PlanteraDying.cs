using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Config;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Common.Cutscenes;

/// <summary>Plantera does not drop at once: it hangs convulsing while its tentacles burst one by one,
/// and only then dies, with all the game gives when it does.</summary>
public class PlanteraDying : GlobalNPC
{
	internal const int Death = 210;

	// Ticks since it fell; 0 while it lives.
	private int age;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !BossPatternNPC.Overhauled;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Plantera;

	internal static bool Current(out NPC plant, out int age) {
		plant = null;
		age = 0;
		int index = NPC.FindFirstNPC(NPCID.Plantera);
		if (index < 0 || !Main.npc[index].TryGetGlobalNPC(out PlanteraDying dying) || dying.age == 0) return false;
		(plant, age) = (Main.npc[index], dying.age);
		return true;
	}

	public override bool CheckDead(NPC npc) {
		if (age >= Death || !WispboundWorldConfig.Now.PlanteraDeath) return true;
		if (age == 0) {
			age = 1;
			npc.netUpdate = true;
		}
		npc.life = 1;
		npc.dontTakeDamage = true;
		return false;
	}

	public override bool PreAI(NPC npc) {
		if (age == 0) return true;
		npc.life = 1;
		npc.damage = 0;
		npc.dontTakeDamage = true;
		npc.velocity *= 0.9f;
		float rage = age / (float)Death;
		npc.rotation += (age % 6 < 3 ? 0.09f : -0.09f) * rage;
		age++;
		if (Main.netMode == NetmodeID.MultiplayerClient) return false;
		if (age % 12 == 0) Burst(NPCID.PlanterasTentacle);
		if (age >= Death) {
			npc.dontTakeDamage = false;
			npc.StrikeInstantKill();
		}
		return false;
	}

	private static void Burst(int type) {
		int index = NPC.FindFirstNPC(type);
		if (index >= 0) Main.npc[index].StrikeInstantKill();
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write((short)age);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => age = binaryReader.ReadInt16();
}
