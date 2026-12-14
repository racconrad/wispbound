using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// The alternative to Duke Fishron: lord of the whirlpool, called at the ocean.
[AutoloadBossHead]
public class Vodyanoy : WispBoss
{
	protected override BossSpec Spec => new(52000, 38, 80, 40, 170, 200, 105, 36, new Color(70, 210, 210));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.TruffleWorm, 1, 2), (ItemID.SharkFin, 8, 14), (ItemID.SuperHealingPotion, 6, 10),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 5) {
			case 0: Perform(StageAct.Rise, 130, player => Shapes.Curtain(NPC, Style.Geyser, player.Center, Vector2.UnitY, Enraged ? 8 : 6, 170f, 50, 9)); break;
			case 1: Perform(StageAct.Spin, 150, _ => Shapes.Spiral(NPC, Style.Brine, Enraged ? 5 : 3, 12, 6f)); break;
			case 2:
				Perform(StageAct.Recoil, Enraged ? 230 : 160, _ => {
					Dash();
					Later(75, player => Dash());
					if (Enraged) Later(150, player => Dash());
				});
				break;
			case 3:
				Perform(StageAct.Mark, Enraged ? 180 : 140, player => {
					Shapes.Ring(NPC, Style.Brine, player.Center, 20, 420f, 4.8f, 55, true);
					if (Enraged) Later(65, aim => Shapes.Ring(NPC, Style.Brine, aim.Center, 16, 320f, 4.8f, 45, true));
				});
				break;
			default:
				// A wave from each side, the second one offset so the same gap does not work twice.
				Perform(StageAct.Shake, 120, player => {
					Shapes.Curtain(NPC, Style.Geyser, player.Center, -Vector2.UnitX, 4, 230f, 55, 0);
					Later(45, aim => Shapes.Curtain(NPC, Style.Geyser, aim.Center + new Vector2(0f, 115f), Vector2.UnitX, 4, 230f, 45, 0));
				});
				break;
		}
	}
}
