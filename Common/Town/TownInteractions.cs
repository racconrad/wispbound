using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Town.Routines;

namespace Wispbound.Common.Town;

/// <summary>
/// Now and then an idle townsperson does something of their own, or starts a short exchange with their partner
/// when the partner is close. The server decides, so everyone hears the same.
/// </summary>
public class TownInteractions : GlobalNPC
{
	private const int ActTicks = 90, LineTicks = 210, ReplyDelay = 100, Near = 12 * 16, Audience = 1000;
	private const byte Solo = 1, Pair = 2, Reply = 3;
	private int wait, act, lineTime, reply, facing = -1;
	private string line;
	private byte said, spoken;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && npc.townNPC;

	internal bool Acting => act > 0;

	// Spread out, or a whole village would act in unison after loading.
	public override void SetDefaults(NPC npc) => wait = Main.rand.Next(300, 1500);

	public override void PostAI(NPC npc) {
		if (!Neighbours.TryGet(npc.type, out Neighbour who)) return;
		if (lineTime > 0) lineTime--;
		// Anything that gets them moving ends the moment.
		if (!Idle(npc)) act = 0;
		if (act > 0) {
			act--;
			if (!Main.dedServ) TownFlourish.Play(npc, who, act);
		}
		// The server decides who says what; clients hear of it in ReceiveExtraAI.
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		if (act > 0 && facing >= 0 && Main.npc[facing].active)
			npc.direction = npc.spriteDirection = Main.npc[facing].Center.X < npc.Center.X ? -1 : 1;
		if (reply > 0 && --reply == 0 && Idle(npc)) Say(npc, who, Reply, who.Reply);
		if (--wait > 0) return;
		wait = Main.rand.Next(900, 2100);
		if (lineTime > 0 || !Idle(npc) || !Watched(npc)) return;
		facing = Partner(npc);
		if (facing < 0 || Main.rand.NextBool(3)) {
			facing = -1;
			Say(npc, who, Solo, who.Solo);
			return;
		}
		NPC other = Main.npc[facing];
		Neighbours.TryGet(other.type, out Neighbour them);
		Say(npc, who, Pair, them.Face);
		TownInteractions answer = other.GetGlobalNPC<TownInteractions>();
		answer.reply = ReplyDelay;
		answer.facing = npc.whoAmI;
		answer.wait = Main.rand.Next(900, 2100);
	}

	private void Say(NPC npc, Neighbour who, byte kind, int emote) {
		(said, spoken) = ((byte)(said + 1), kind);
		Show(who);
		EmoteBubble.NewBubble(emote, new WorldUIAnchor(npc), ActTicks);
		npc.netUpdate = true;
	}

	private void Show(Neighbour who) {
		string kind = spoken == Pair ? "Pair" : spoken == Reply ? "Reply" : "Solo";
		line = Language.GetTextValue($"Mods.Wispbound.Town.{who.Key}.{kind}");
		lineTime = LineTicks;
		act = ActTicks;
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
		writer.Write(said);
		writer.Write(spoken);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) {
		byte count = reader.ReadByte(), kind = reader.ReadByte();
		if (count == said) return;
		(said, spoken) = (count, kind);
		if (Neighbours.TryGet(npc.type, out Neighbour who)) Show(who);
	}

	// Standing or sitting, with nothing else to do and no player at their counter.
	private static bool Idle(NPC npc) {
		if (npc.velocity != Vector2.Zero || npc.ai[0] is not (0f or 5f)) return false;
		if (npc.TryGetGlobalNPC(out TownRoutine routine) && routine.Busy) return false;
		foreach (Player player in Main.ActivePlayers)
			if (player.talkNPC == npc.whoAmI) return false;
		return true;
	}

	private static bool Watched(NPC npc) {
		foreach (Player player in Main.ActivePlayers)
			if (player.Center.WithinRange(npc.Center, Audience)) return true;
		return false;
	}

	private static int Partner(NPC npc) {
		if (!Neighbours.TryPartner(npc.type, out int type)) return -1;
		int index = NPC.FindFirstNPC(type);
		if (index < 0) return -1;
		NPC other = Main.npc[index];
		return Idle(other) && other.GetGlobalNPC<TownInteractions>().lineTime == 0
			&& Vector2.Distance(npc.Center, other.Center) < Near
			&& Collision.CanHitLine(npc.position, npc.width, npc.height, other.position, other.width, other.height)
			? index : -1;
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (lineTime <= 0 || npc.IsABestiaryIconDummy) return;
		Utils.DrawBorderString(spriteBatch, line, npc.Top - screenPos + new Vector2(0f, -62f),
			Color.White * MathHelper.Min(1f, lineTime / 30f), 0.85f, 0.5f);
	}
}
