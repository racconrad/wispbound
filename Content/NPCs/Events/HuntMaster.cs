using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Items.Events;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Gallops sine waves across the sky with phantom riders, unleashes bounding spectral hounds and calls arrow walls.</summary>
[AutoloadBossHead]
public partial class HuntMaster : EventChampion
{
	private const int Ready = 0, Gallop = 1, Volley = 2, Pack = 3;
	private const int PassTicks = 100;
	private const int RowHeight = 32;
	private const int Rows = 8;
	private int heading = 1;
	private int gap;
	private byte cycleStep;
	private bool crossQueued;

	/// <summary>Offset from the start of a pass after t ticks; tick 42 crosses the starting height again.</summary>
	public static Vector2 Wave(float t, int heading) => new(heading * 13f * t, MathF.Sin(t * 0.075f) * 170f);

	private Vector2 Spot {
		get => new(NPC.ai[2], NPC.ai[3]);
		set => (NPC.ai[2], NPC.ai[3]) = (value.X, value.Y);
	}

	private static bool Open(int row, int gap) => Math.Abs(row * RowHeight - gap) <= 48;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.npcFrameCount[Type] = 6;
	}

	protected override SoundStyle? IntroSound => BossAudio.HuntMasterIntro;

	public override void SetDefaults() {
		Stats(76, 84, 12000, 58, 28, 8);
		NPC.DeathSound = BossAudio.HuntMasterDeath;
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int first = SecondPhase ? 3 : 0;
		int frame = NPC.frame.Y / frameHeight;
		if (frame < first || frame >= first + 3)
			frame = first;
		if (++NPC.frameCounter >= 7) {
			NPC.frameCounter = 0;
			frame = first + (frame - first + 1) % 3;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => State == Gallop;

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((sbyte)heading);
		writer.Write((short)gap);
		writer.Write(cycleStep);
		writer.Write(crossQueued);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		heading = reader.ReadSByte();
		gap = reader.ReadInt16();
		cycleStep = reader.ReadByte();
		crossQueued = reader.ReadBoolean();
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (NPC.IsABestiaryIconDummy || Spot == Vector2.Zero)
			return true;
		var warning = new Color(150, 220, 255) * 0.55f;
		if (State == Ready && Timer > 1) {
			for (int t = 0; t < PassTicks; t += 4)
				Telegraph.Line(Spot + Wave(t, heading), Spot + Wave(t + 2, heading), warning, 4f);
		}
		else if (State == Volley && Timer > 1 && Timer < 60) {
			for (int row = -Rows; row <= Rows; row++) {
				if (Open(row, gap))
					continue;
				Vector2 from = Spot + new Vector2(-heading * 800f, row * RowHeight);
				Telegraph.Line(from, from + new Vector2(heading * 1600f, 0f), warning * (Timer / 60f), 2f);
			}
		}
		return true;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HornOfTheHunt>()));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HuntSpur>()));
		npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 8, 14));
	}
}
