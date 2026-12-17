using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// Early hardmode: misfortune with one eye. It stares, closes curses around you and blinks behind you.
[AutoloadBossHead]
public class OneEyedLikho : WispBoss
{
	protected override BossSpec Spec => new(20000, 24, 62, 30, 90, 150, 120, 20, new Color(190, 140, 255));

	protected override (int Item, int Min, int Max)[] Rewards => new (int, int, int)[] {
		(ItemID.SoulofNight, 12, 18), (ItemID.SoulofLight, 12, 18), (ItemID.GreaterHealingPotion, 5, 10),
	};

	protected override void Attack(Player target, int step) {
		switch (step % 4) {
			case 0:
				// Three stares, each aimed when it opens.
				Perform(StageAct.Mark, 130, _ => {
					for (int i = 0; i < 3; i++) Later(1 + i * 30, player => Shapes.Beam(NPC, Style.Gaze, player.Center, 40));
				});
				break;
			case 1:
				Perform(StageAct.Mark, 180, player => BossPatternNPC.Shot(NPC, ModContent.ProjectileType<LikhoEye>(),
					player.Center + new Vector2(0f, -200f), Vector2.Zero, ShotDamage));
				break;
			case 2:
				Perform(StageAct.Shake, 90, player => {
					Blink(player);
					Later(20, aim => Shapes.Fan(NPC, Style.Curse, aim.Center, Enraged ? 9 : 6, 0.22f, 8f, 30));
				});
				break;
			default:
				Perform(StageAct.Rise, 120, player => {
					Shapes.Star(NPC, Style.Gaze, player.Center, 3, 0f, 55);
					if (Enraged) Later(40, aim => Shapes.Star(NPC, Style.Gaze, aim.Center, 3, MathHelper.Pi / 6f, 45));
				});
				break;
		}
	}

	private void Blink(Player target) {
		SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
		NPC.Center = target.Center + new Vector2(-target.direction * 330f, -120f);
		NPC.velocity = Vector2.Zero;
		SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
	}
}
