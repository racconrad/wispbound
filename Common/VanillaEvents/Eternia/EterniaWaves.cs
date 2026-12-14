using System;
using System.IO;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The Old One's Army, shorter and harsher: the waves before the last ask for fewer kills, the last one for more,
// and the breaks to prepare are longer.
public class EterniaWaves : ModSystem
{
	private const int Break = 60 * 60;
	private const float EarlyQuota = 0.7f, FinalQuota = 1.5f, MedalBonus = 1.25f;

	// Fractions of a kill point and of a medal still owed.
	private static float points, medals;
	internal static int Cleared { get; private set; }

	internal static int Waves => DD2Event.OngoingDifficulty == 1 ? 5 : 7;
	internal static bool FinalWave => DD2Event.Ongoing && Cleared == Waves - 1 && DD2Event.TimeLeftBetweenWaves <= 0;

	internal static EventStatus? Status => !DD2Event.Ongoing ? null
		: new(EventHud.Text("Army"), EventHud.Text("Wave", Cleared + 1, Waves));

	public override void Load() {
		On_DD2Event.CheckProgress += Count;
		IL_DD2Event.CheckProgress += Requota;
		On_DD2Event.DropMedals += Reward;
	}

	public override void Unload() {
		On_DD2Event.CheckProgress -= Count;
		IL_DD2Event.CheckProgress -= Requota;
		On_DD2Event.DropMedals -= Reward;
	}

	public override void ClearWorld() {
		Cleared = 0;
		points = medals = 0f;
	}

	public override void PostUpdateWorld() {
		if (!DD2Event.Ongoing) ClearWorld();
	}

	private static void Count(On_DD2Event.orig_CheckProgress orig, int slain) {
		int wave = NPC.waveNumber;
		orig(slain);
		if (NPC.waveNumber != wave + 1 || DD2Event.WonThisRun) return;
		Cleared++;
		DD2Event.TimeLeftBetweenWaves = Break;
		if (Main.netMode != NetmodeID.Server) return;
		NetMessage.SendData(MessageID.CrystalInvasionSendWaitTime, number: Break);
		NetMessage.SendData(MessageID.WorldData);
	}

	private static void Requota(ILContext il) {
		ILCursor cursor = new(il);
		if (!cursor.TryGotoNext(MoveType.After, i => i.MatchCall(typeof(DD2Event), "GetMonsterPointsWorth")))
			throw new InvalidOperationException("Old One's Army kill points not found");
		cursor.Emit(OpCodes.Ldarg_0);
		cursor.EmitDelegate<Func<int, int, int>>(Weigh);
	}

	// Each kill is worth more or less of the game's own quota, so its progress bar stays true.
	private static int Weigh(int worth, int slain) {
		// A boss that closes a wave must count whole, and Betsy's wave is measured by her life.
		if (slain is NPCID.DD2DarkMageT1 or NPCID.DD2DarkMageT3 or NPCID.DD2OgreT2 or NPCID.DD2OgreT3 or NPCID.DD2Betsy) return worth;
		bool final = NPC.waveNumber == Waves;
		if (final && DD2Event.OngoingDifficulty == 3) return worth;
		points += worth / (final ? FinalQuota : EarlyQuota);
		int whole = (int)points;
		points -= whole;
		return whole;
	}

	private static void Reward(On_DD2Event.orig_DropMedals orig, int count) {
		medals += count * MedalBonus;
		int whole = (int)medals;
		medals -= whole;
		orig(whole);
	}

	public override void NetSend(BinaryWriter writer) => writer.Write((byte)Cleared);

	public override void NetReceive(BinaryReader reader) => Cleared = reader.ReadByte();
}
