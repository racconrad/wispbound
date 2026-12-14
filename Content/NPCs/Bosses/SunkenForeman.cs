using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// Pre-hardmode, after Skeletron: a drowned mine boss who brings the ceiling down.
[AutoloadBossHead]
public class SunkenForeman : WispBoss
{
	protected override BossSpec Spec => new(7000, 14, 36, 16, 150, 190, 130, 12, new Color(255, 140, 50));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.GoldBar, 12, 20), (ItemID.Obsidian, 15, 25), (ItemID.HealingPotion, 5, 10),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 4) {
			case 0: Perform(StageAct.Recoil, 90, Toss); break;
			case 1:
				Perform(StageAct.Shake, 160, player => {
					Shapes.Curtain(NPC, Style.CaveIn, player.Center, -Vector2.UnitY, 5, 210f, 55, 8);
					if (Enraged) Later(55, aim => Shapes.Curtain(NPC, Style.CaveIn, aim.Center + new Vector2(105f, 0f), -Vector2.UnitY, 5, 210f, 45, 6));
				});
				break;
			case 2: Perform(StageAct.Recoil, 80, _ => Dash()); break;
			default:
				Perform(StageAct.Rise, 80, _ => Shapes.Ring(NPC, Style.Rock, NPC.Center, Enraged ? 18 : 12, 70f, 6f, 30, false));
				break;
		}
	}

	private void Toss(Player target) =>
		Shapes.Fan(NPC, Style.Rock, target.Center + new Vector2(0f, -220f), Enraged ? 7 : 5, 0.2f, 9f, 35);
}
