using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// After the three mechanical bosses. His death is hidden in a needle: the first time he falls, he gets back up.
[AutoloadBossHead]
public class KoscheiDeathless : WispBoss
{
	private bool revived;

	protected override BossSpec Spec => new(34000, 32, 70, 30, 100, 200, 115, 28, new Color(110, 255, 180));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.HallowedBar, 18, 26), (ItemID.LifeFruit, 1, 2), (ItemID.GreaterHealingPotion, 8, 14),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 4) {
			case 0:
				float side = Main.rand.NextBool() ? 1f : -1f;
				Perform(StageAct.Rise, 120, player => Shapes.Curtain(NPC, Style.Soul, player.Center, new Vector2(side, 0f), 6, 130f, 50, 7));
				break;
			case 1: Perform(StageAct.Spin, 130, _ => Shapes.Spiral(NPC, Style.Needle, revived ? 5 : 4, 9, 7f)); break;
			case 2:
				Perform(StageAct.Recoil, 130, _ => {
					for (int i = 0; i < (Enraged ? 4 : 3); i++)
						Later(1 + i * 22, player => Shapes.Fan(NPC, Style.Needle, player.Center, 5, 0.16f, 11f, 22));
				});
				break;
			default:
				Perform(StageAct.Mark, 90, player => Shapes.Star(NPC, Style.Soul, player.Center, 4, Main.rand.NextFloat(MathHelper.Pi), 60));
				break;
		}
	}

	public override bool CheckDead() {
		if (revived) return true;
		revived = true;
		NPC.life = NPC.lifeMax * 2 / 5;
		NPC.netUpdate = true;
		SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.4f }, NPC.Center);
		// Getting back up is its own scene: he shudders, then bursts with needles.
		Interrupt();
		Perform(StageAct.Shake, 90, _ => Shapes.Ring(NPC, Style.Needle, NPC.Center, 28, 90f, 6.5f, 45, false));
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		base.SendExtraAI(writer);
		writer.Write(revived);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		base.ReceiveExtraAI(reader);
		revived = reader.ReadBoolean();
	}
}
