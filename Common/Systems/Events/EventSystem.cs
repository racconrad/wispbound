using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Events;

public class EventSystem : ModSystem
{
	public static EventId Current { get; private set; }
	public static Vector2 Anchor;
	public static float Progress;

	// Indexed by EventId.
	private static readonly WorldEvent[] Events = [null, new KupalaNight(), new MillFlood(), new SkyStorm(), new WildHunt(), new PoludnitsaHour()];

	/// <summary>True while anything that must not overlap an event is going on. Safe on clients.</summary>
	public static bool Busy => Current != EventId.None || SpiritVeilSystem.VeilActive || EventWorld.AnyBoss()
		|| Main.invasionType != InvasionID.None || Main.pumpkinMoon || Main.snowMoon;

	public static bool CanSummon(EventId id, Player player) =>
		id > EventId.None && (int)id < Events.Length && !Busy && Events[(int)id].CanSummon(player);

	public static bool Start(EventId id, Vector2 anchor) {
		if (Main.netMode == NetmodeID.MultiplayerClient || Busy)
			return false;

		Current = id;
		Anchor = anchor;
		Progress = 0f;
		EventWorld.Announce(id + ".Start");
		Events[(int)id].Begin();
		Sync();
		return true;
	}

	public static void End(bool won) => Finish(won, Current + (won ? ".Win" : ".Lose"));

	private static void Finish(bool won, string message) {
		if (Current == EventId.None)
			return;

		WorldEvent ending = Events[(int)Current];
		Current = EventId.None;
		ending.Cleanup(won);
		EventWorld.RemoveEnemies();
		EventWorld.Announce(message);
		Sync();
	}

	internal static void NotifyKill(NPC npc) {
		if (Current != EventId.None)
			Events[(int)Current].OnKill(npc);
	}

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;

		if (Current == EventId.None) {
			if (Main.GameUpdateCount % 60 != 0 || Busy)
				return;
			for (int i = 1; i < Events.Length; i++) {
				if (Events[i].RollTrigger() && Start((EventId)i, Anchor))
					return;
			}
			return;
		}

		if (EventWorld.AnyBoss()) {
			Finish(false, "Interrupted");
			return;
		}

		Events[(int)Current].Update();
		if (Current != EventId.None && Main.GameUpdateCount % 60 == 0)
			Sync();
	}

	private static void Sync() {
		if (Main.netMode == NetmodeID.Server)
			NetMessage.SendData(MessageID.WorldData);
	}

	// Events are never saved: leaving the world cancels them.
	public override void ClearWorld() {
		Current = EventId.None;
		Anchor = Vector2.Zero;
		Progress = 0f;
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)Current);
		writer.WriteVector2(Anchor);
		writer.Write(Progress);
	}

	public override void NetReceive(BinaryReader reader) {
		Current = (EventId)reader.ReadByte();
		Anchor = reader.ReadVector2();
		Progress = reader.ReadSingle();
	}
}
