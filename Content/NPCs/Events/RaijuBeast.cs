using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Events;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Bounds on crisp spark-hops, rides jagged lightning forks, scatters ricocheting ball lightning and discharges across the ground.</summary>
[AutoloadBossHead]
public partial class RaijuBeast : EventChampion
{
	private const int SnapHop = 0, Aim = 1, Ride = 2, BallCoil = 3, Dive = 4, Crackle = 5, Pant = 6;
	private const int LegTicks = 12;
	private readonly Vector2[] fork = new Vector2[5];
	private byte forkPoints = 4;
	private byte hopsDone;
	private byte cycleStep;
	private Vector2 hopGoal;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.npcFrameCount[Type] = 6;
	}

	protected override SoundStyle? IntroSound => BossAudio.RaijuIntro;

	public override void SetDefaults() {
		Stats(76, 52, 2600, 36, 10, 2);
		NPC.DeathSound = BossAudio.RaijuDeath;
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int first = SecondPhase ? 3 : 0;
		int frame = NPC.frame.Y / frameHeight;
		if (frame < first || frame >= first + 3)
			frame = first;
		if (++NPC.frameCounter >= 6) {
			NPC.frameCounter = 0;
			frame = first + (frame - first + 1) % 3;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot) => State == Ride;

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write(forkPoints);
		writer.Write(hopsDone);
		writer.Write(cycleStep);
		writer.WriteVector2(hopGoal);
		foreach (Vector2 point in fork)
			writer.WriteVector2(point);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		forkPoints = reader.ReadByte();
		hopsDone = reader.ReadByte();
		cycleStep = reader.ReadByte();
		hopGoal = reader.ReadVector2();
		for (int i = 0; i < fork.Length; i++)
			fork[i] = reader.ReadVector2();
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (State != Aim || Timer < 2 || NPC.IsABestiaryIconDummy)
			return true;
		Color warning = BossColors.Storm * (0.25f + 0.5f * Timer / 40f);
		for (int i = 1; i < forkPoints; i++)
			Telegraph.Line(fork[i - 1], fork[i], warning, 3f);
		return true;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 1, 12, 18));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RaijuTail>()));
	}
}
