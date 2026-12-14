using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// After Plantera: three heads, and each one breathes in turn.
[AutoloadBossHead]
public class ZmeyGorynych : WispBoss
{
	protected override BossSpec Spec => new(60000, 40, 90, 42, 190, 170, 105, 40, new Color(255, 110, 40));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.Ectoplasm, 15, 24), (ItemID.BeetleHusk, 6, 10), (ItemID.SuperHealingPotion, 6, 10),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 5) {
			case 0:
				// Left head, middle head, right head.
				Perform(StageAct.Recoil, 110, _ => {
					for (int head = -1; head <= 1; head++) {
						int offset = head;
						Later(1 + (head + 1) * 24, player => Shapes.Fan(NPC, Style.DragonFire,
							player.Center + new Vector2(offset * 260f, 0f), Enraged ? 6 : 4, 0.14f, 10f, 26));
					}
				});
				break;
			case 1:
				float turn = Main.rand.NextFloat(MathHelper.Pi);
				Perform(StageAct.Mark, 120, player => {
					Shapes.Star(NPC, Style.Breath, player.Center, 3, turn, 55);
					Later(40, aim => Shapes.Star(NPC, Style.Breath, aim.Center, 3, turn + MathHelper.Pi / 6f, 45));
				});
				break;
			case 2: Perform(StageAct.Rise, 130, player => Shapes.Curtain(NPC, Style.Breath, player.Center, -Vector2.UnitY, Enraged ? 8 : 6, 175f, 55, 7)); break;
			case 3:
				Perform(StageAct.Recoil, Enraged ? 170 : 80, _ => {
					Dash();
					if (Enraged) Later(85, player => Dash());
				});
				break;
			default: Perform(StageAct.Shake, 90, _ => Shapes.Ring(NPC, Style.DragonFire, NPC.Center, 22, 80f, 7f, 30, false)); break;
		}
	}
}
