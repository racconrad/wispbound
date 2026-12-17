using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// Before Plantera, in the jungle: she flies in her mortar and pounds with the pestle.
[AutoloadBossHead]
public class BabaYaga : WispBoss
{
	protected override BossSpec Spec => new(40000, 34, 72, 32, 100, 150, 110, 32, new Color(160, 230, 90));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.ChlorophyteBar, 14, 22), (ItemID.LifeFruit, 1, 3), (ItemID.GreaterHealingPotion, 8, 14),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 5) {
			case 0:
				// The pestle lands where you are standing, three times.
				Perform(StageAct.Mark, 120, _ => {
					for (int i = 0; i < 3; i++)
						Later(1 + i * 32, player => Shapes.Curtain(NPC, Style.Pestle, player.Center, -Vector2.UnitY, 1, 0f, 34, 0));
				});
				break;
			case 1:
				Perform(StageAct.Spin, 160, _ => {
					for (int i = 0; i < (Enraged ? 3 : 2); i++)
						Later(1 + i * 48, player => BossPatternNPC.Shot(NPC, ModContent.ProjectileType<LockingRune>(), player.Center, Vector2.Zero, ShotDamage));
				});
				break;
			case 2: Perform(StageAct.Recoil, 80, _ => Dash()); break;
			case 3: Perform(StageAct.Shake, 130, _ => Shapes.Spiral(NPC, Style.Hex, Enraged ? 4 : 3, 6, 5.5f)); break;
			default:
				float side = Main.rand.NextBool() ? 1f : -1f;
				Perform(StageAct.Rise, 120, player => Shapes.Curtain(NPC, Style.Pestle, player.Center, new Vector2(side, 0f), Enraged ? 4 : 3, 250f, 55, 14));
				break;
		}
	}
}
