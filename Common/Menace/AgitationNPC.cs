using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Menace;

/// <summary>Enemies born near an agitated player are tougher, and more of them come.</summary>
public class AgitationNPC : GlobalNPC
{
	private byte stirred;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (!Menace.On || !Menace.Ordinary(npc)) return;
		Player player = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
		stirred = (byte)player.GetModPlayer<AgitationPlayer>().Value;
		if (stirred > 0) npc.netUpdate = true;
	}

	// Scaled at the blows, so every client agrees without touching life totals.
	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (stirred > 0) modifiers.FinalDamage /= 1f + Agitation.Life(stirred, Main.masterMode);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (stirred > 0) modifiers.SourceDamage *= 1f + Agitation.Damage(stirred, Main.masterMode);
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!Menace.At(player)) return;
		float more = 1f + Agitation.Spawns(player.GetModPlayer<AgitationPlayer>().Value, Main.masterMode);
		spawnRate = (int)(spawnRate / more);
		maxSpawns = (int)(maxSpawns * more);
	}

	public override void OnKill(NPC npc) {
		if (!Menace.On || !Menace.Ordinary(npc)) return;
		for (int i = 0; i < Main.maxPlayers; i++)
			if (npc.playerInteraction[i] && Main.player[i].active) Main.player[i].GetModPlayer<AgitationPlayer>().Stir(Agitation.Kill);
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
		bits.WriteBit(stirred > 0);
		if (stirred > 0) writer.Write(stirred);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) => stirred = bits.ReadBit() ? reader.ReadByte() : (byte)0;
}
