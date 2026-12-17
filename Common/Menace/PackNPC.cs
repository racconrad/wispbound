using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Menace;

/// <summary>Some walking enemies arrive with a leader. While it lives they hold together; when it falls they run.</summary>
public class PackNPC : GlobalNPC
{
	private const int ExpertOdds = 16, MasterOdds = 10, FleeTicks = 300;

	private bool leader;
	private int follows = -1, flee;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (Main.netMode == NetmodeID.MultiplayerClient || source is not EntitySource_SpawnNPC || Main.invasionType > 0 || npc.aiStyle != NPCAIStyleID.Fighter
			|| !Menace.Ordinary(npc) || !Menace.Near(npc) || !Main.rand.NextBool(Main.masterMode ? MasterOdds : ExpertOdds)) return;
		leader = true;
		for (int n = Main.rand.Next(2, 4); n > 0; n--) {
			int x = (int)npc.Center.X + Main.rand.Next(-80, 81), y = (int)npc.Bottom.Y;
			if (Collision.SolidCollision(new Vector2(x - npc.width / 2, y - npc.height), npc.width, npc.height)) x = (int)npc.Center.X;
			int index = NPC.NewNPC(new EntitySource_Parent(npc), x, y, npc.type);
			if (index >= Main.maxNPCs) break;
			Main.npc[index].GetGlobalNPC<PackNPC>().follows = npc.whoAmI;
			Main.npc[index].netUpdate = true;
		}
		npc.netUpdate = true;
	}

	public override void PostAI(NPC npc) {
		if (leader && !Main.dedServ && Main.rand.NextBool(3))
			Dust.NewDustPerfect(npc.Top + new Vector2(Main.rand.NextFloat(-8f, 8f), -6f), DustID.GoldFlame, new Vector2(0f, -0.5f)).noGravity = true;
		if (flee <= 0) return;
		flee--;
		npc.direction = npc.spriteDirection = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)].Center.X < npc.Center.X ? 1 : -1;
		npc.velocity.X = npc.direction * 2.6f;
	}

	public override void OnKill(NPC npc) {
		if (!leader) return;
		foreach (NPC other in Main.ActiveNPCs)
			if (other.TryGetGlobalNPC(out PackNPC pack) && pack.follows == npc.whoAmI) {
				pack.follows = -1;
				pack.flee = FleeTicks;
				other.netUpdate = true;
			}
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (leader) modifiers.FinalDamage *= 0.7f;
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (leader) modifiers.SourceDamage *= 1.15f;
	}

	public override void ModifyTypeName(NPC npc, ref string typeName) {
		if (leader) typeName = Language.GetTextValue("Mods.Wispbound.Menace.Leader", typeName);
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
		bits.WriteBit(leader);
		bits.WriteBit(flee > 0);
		if (flee > 0) writer.Write((short)flee);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) {
		leader = bits.ReadBit();
		flee = bits.ReadBit() ? reader.ReadInt16() : 0;
	}
}
