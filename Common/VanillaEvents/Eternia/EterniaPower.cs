using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Common.VanillaEvents.Eternia;

// What the crystal holds during the event: its mana, the turret upgrades chosen and the spell cooldowns.
public class EterniaPower : ModSystem
{
	private const int ManaCap = 300, SyncEvery = 60;
	// Mana is the only limit on spells: 100 of it takes three and a half minutes, half that on the last wave.
	private const float Regen = 100f / (60 * 210);

	internal static int Damage, Pierce, Flame, Ichor, Picks, Stasis, Fury, Aegis;
	// Extra life over the crystal and how long it lasts.
	internal static int Shield, ShieldMax, ShieldTime;
	internal static float Mana;
	internal static readonly int[] Cooldowns = new int[9];
	private static bool resting, running;
	private static int seenPicks;

	// The pool grows with every wave survived.
	internal static int MaxMana => Math.Min(ManaCap, 100 + 20 * EterniaWaves.Cleared);

	public override void ClearWorld() {
		Damage = Pierce = Flame = Ichor = Picks = Stasis = Fury = Aegis = Shield = ShieldMax = ShieldTime = 0;
		Mana = 0f;
		Array.Clear(Cooldowns);
		resting = running = false;
		seenPicks = 0;
	}

	public override void PostUpdateTime() {
		if (Stasis > 0) Stasis--;
		if (Fury > 0) Fury--;
		if (Aegis > 0) Aegis--;
		if (ShieldTime > 0 && --ShieldTime == 0) Shield = 0;
		for (int i = 0; i < Cooldowns.Length; i++)
			if (Cooldowns[i] > 0) Cooldowns[i]--;
	}

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		if (!DD2Event.Ongoing) {
			if (!running) return;
			ClearWorld();
			Sync();
			return;
		}
		running = true;
		Mana = Math.Min(MaxMana, Mana + Regen * (EterniaWaves.FinalWave ? 2f : 1f));
		bool now = DD2Event.TimeLeftBetweenWaves > 0;
		// An upgrade before every second wave, and always before the last one.
		int next = EterniaWaves.Cleared + 1;
		if (now && !resting && (next % 2 == 0 || next == EterniaWaves.Waves)) {
			Picks++;
		}
		resting = now;
		if (Main.GameUpdateCount % SyncEvery == 0) Sync();
	}

	// The stand shows its picks only once opened, so a new one is pointed out where it is spent.
	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		int crystal = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (Picks > seenPicks && crystal >= 0)
			ChatNotice.Popup(EventHud.Text("Upgrade"), new Color(255, 214, 130), Main.npc[crystal].getRect());
		seenPicks = Picks;
	}

	internal static void Upgrade(EventRequest which) {
		if (!DD2Event.Ongoing || Picks <= 0) return;
		Picks--;
		if (which == EventRequest.Damage) Damage++;
		else if (which == EventRequest.Pierce) Pierce++;
		else if (which == EventRequest.Flame) Flame++;
		else Ichor++;
		Sync();
	}

	internal static void Sync() {
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)Damage);
		writer.Write((byte)Pierce);
		writer.Write((byte)Flame);
		writer.Write((byte)Ichor);
		writer.Write((byte)Picks);
		writer.Write((short)Stasis);
		writer.Write((short)Fury);
		writer.Write((short)Aegis);
		writer.Write(Shield);
		writer.Write(ShieldMax);
		writer.Write((short)ShieldTime);
		writer.Write(Mana);
		foreach (int cooldown in Cooldowns) writer.Write((short)cooldown);
	}

	public override void NetReceive(BinaryReader reader) {
		Damage = reader.ReadByte();
		Pierce = reader.ReadByte();
		Flame = reader.ReadByte();
		Ichor = reader.ReadByte();
		Picks = reader.ReadByte();
		Stasis = reader.ReadInt16();
		Fury = reader.ReadInt16();
		Aegis = reader.ReadInt16();
		Shield = reader.ReadInt32();
		ShieldMax = reader.ReadInt32();
		ShieldTime = reader.ReadInt16();
		Mana = reader.ReadSingle();
		for (int i = 0; i < Cooldowns.Length; i++) Cooldowns[i] = reader.ReadInt16();
	}
}
