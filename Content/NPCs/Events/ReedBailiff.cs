using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Events;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Wades in heavy grounded strides; sends rolling tidal bores, casts seizure nets and rolls heavy millstones along the floor.</summary>
[AutoloadBossHead]
public partial class ReedBailiff : EventChampion
{
	private const int Stride = 0, SluiceTide = 1, Seizure = 2, Millstones = 3;
	private byte cycleStep;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.npcFrameCount[Type] = 6;
	}

	protected override SoundStyle? IntroSound => BossAudio.ReedBailiffIntro;

	public override void SetDefaults() {
		Stats(50, 88, 1600, 28, 8, 1);
		NPC.DeathSound = BossAudio.ReedBailiffDeath;
	}

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		int first = SecondPhase ? 3 : 0;
		int frame = NPC.frame.Y / frameHeight;
		if (frame < first || frame >= first + 3)
			frame = first;
		if (++NPC.frameCounter >= 9) {
			NPC.frameCounter = 0;
			frame = first + (frame - first + 1) % 3;
		}
		NPC.frame.Y = frame * frameHeight;
	}

	public override void SendExtraAI(BinaryWriter writer) => writer.Write(cycleStep);

	public override void ReceiveExtraAI(BinaryReader reader) => cycleStep = reader.ReadByte();

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RollingMillstone>(), 3));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SporeGland>(), 1, 3, 6));
	}
}
