using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Common.Config;

namespace Wispbound.Common.Cutscenes;

/// <summary>The Wall does not drop at once: it halts and comes apart section by section, from its ends to the mouth,
/// and only then dies, with all the game gives and starts when it does.</summary>
public class WallDying : GlobalNPC
{
	internal const int Section = 130, Sections = 6;
	internal const int Beat = 34;
	private const int First = 40;
	internal const int Mouth = First + Sections * Beat, Death = Mouth + 90;

	// Ticks since it fell; 0 while it lives. Kept on the mouth alone.
	private int age;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !BossPatternNPC.Overhauled;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		entity.type is NPCID.WallofFlesh or NPCID.WallofFleshEye or NPCID.TheHungry or NPCID.TheHungryII;

	internal static bool Current(out NPC wall, out int age) {
		wall = null;
		age = 0;
		if (Main.wofNPCIndex < 0) return false;
		NPC found = Main.npc[Main.wofNPCIndex];
		if (!found.active || !found.TryGetGlobalNPC(out WallDying dying) || dying.age == 0) return false;
		(wall, age) = (found, dying.age);
		return true;
	}

	// The tick at which the section this many steps from the mouth bursts.
	internal static int Time(int section) => First + (Sections - section) * Beat;

	// Flesh is eaten away piece by piece through the beat before its section bursts; the mouth's own holds until the end.
	internal static bool Gone(float y, int column = 0) {
		if (!Current(out NPC wall, out int age)) return false;
		int section = Math.Min(Sections, (int)(Math.Abs(y - wall.Center.Y) / Section));
		if (section == 0) return false;
		return age > Time(section) - Math.Abs((int)(y / 28f) * 13 + column * 7) % Beat;
	}

	public override bool CheckDead(NPC npc) {
		if (npc.type != NPCID.WallofFlesh || age >= Death || !WispboundWorldConfig.Now.WallDeath) return true;
		if (age == 0) {
			age = 1;
			npc.netUpdate = true;
		}
		npc.life = 1;
		npc.dontTakeDamage = true;
		return false;
	}

	public override bool PreAI(NPC npc) {
		bool mouth = npc.type == NPCID.WallofFlesh;
		if (mouth ? age == 0 : !Current(out _, out _)) return true;
		npc.velocity = Vector2.Zero;
		npc.damage = 0;
		npc.dontTakeDamage = true;
		bool server = Main.netMode != NetmodeID.MultiplayerClient;
		if (mouth) {
			npc.life = 1;
			if (++age >= Death && server) Finish(npc);
		}
		else if (npc.type != NPCID.WallofFleshEye && server) Finish(npc);
		return false;
	}

	private static void Finish(NPC npc) {
		npc.dontTakeDamage = false;
		npc.StrikeInstantKill();
	}

	public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => !Gone(npc.Center.Y);

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write((short)age);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => age = binaryReader.ReadInt16();
}
