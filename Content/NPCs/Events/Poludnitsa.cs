using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Items.Events;

namespace Wispbound.Content.NPCs.Events;

/// <summary>
/// Lady Midday: paces the desert through heat-mirage steps, hurls a reaping boomerang sickle,
/// ignites ground heat-shimmer pools and asks midday riddles that invert in Phase 2.
/// </summary>
[AutoloadBossHead]
public partial class Poludnitsa : EventChampion
{
	private const int Step = 0, Sickle = 1, Mirage = 2, Riddle = 3;
	private const int SickleWindup = 40;
	private const int AskTicks = 60;
	private const int GazeTicks = 42;
	private const float RiddleRange = 1200f;

	private bool reverseRiddle;
	private byte cycleStep;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.npcFrameCount[Type] = 6;
	}

	protected override SoundStyle? IntroSound => BossAudio.PoludnitsaIntro;

	public override void SetDefaults() {
		Stats(44, 84, 1300, 28, 6, 1);
		NPC.DeathSound = BossAudio.PoludnitsaDeath;
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int first = SecondPhase ? 3 : 0;
		int frame = NPC.frame.Y / frameHeight;
		if (frame < first || frame >= first + 3)
			frame = first;
		if (++NPC.frameCounter >= 8) {
			NPC.frameCounter = 0;
			frame = first + (frame - first + 1) % 3;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => State == Step && Timer > 18;

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(reverseRiddle);
		writer.Write(cycleStep);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		reverseRiddle = reader.ReadBoolean();
		cycleStep = reader.ReadByte();
	}

	// A sun closes over the local player while the riddle is asked, then burns while she watches.
	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Player me = Main.LocalPlayer;
		if (State != Riddle || NPC.IsABestiaryIconDummy || Timer >= AskTicks + GazeTicks
			|| NPC.Distance(me.Center) > RiddleRange)
			return;

		Vector2 sun = me.Top - new Vector2(0f, 42f);
		bool gazing = Timer >= AskTicks;
		float radius = gazing ? 12f : 12f + 28f * (1f - Timer / (float)AskTicks);
		Color askColor = reverseRiddle ? new Color(255, 135, 75) : new Color(255, 215, 90);
		Color gazeColor = reverseRiddle ? new Color(255, 60, 110) : new Color(255, 90, 60);
		Color color = gazing ? gazeColor : askColor;
		for (int i = 0; i < 8; i++) {
			Vector2 ray = new Vector2(1f, 0f).RotatedBy(i * MathHelper.PiOver4);
			Telegraph.Line(sun + ray * radius, sun + ray * (radius + 10f), color, 4f);
		}
		Telegraph.Box(new Rectangle((int)sun.X - 6, (int)sun.Y - 6, 12, 12), color);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<NoonKerchief>()));
	}
}
