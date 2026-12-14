using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.Oracle;
using Style = Wispbound.Content.Projectiles.VanillaBoss.BossStyles;

namespace Wispbound.Content.NPCs.Bosses;

// The Curse chapter: the world's evil lends the book its colour, never its creatures; both curses are ink.
public partial class UnfinishedTale
{
	// Eruptions burst from the ground one after another, walking towards the boss's side.
	private void Thorns(Player target) {
		if (Timer != 20) return;
		int count = Chapter >= 3 ? 5 : 4;
		float side = NPC.Center.X < target.Center.X ? -1f : 1f;
		for (int i = 0; i < count; i++) {
			Vector2 ground = BossPatternNPC.Ground(target.Center + new Vector2((i - count / 2) * 140f * side, 0f));
			BossPatternNPC.Line(NPC, Style.CorruptEruption, ground, -Vector2.UnitY, 220f, 50 + i * 14, ShotDamage);
		}
	}

	// Drops of cursed ink, tinted by the world's evil, cross from alternating sides at three heights.
	private void CursedInk(Player target) {
		if (Timer is not (20 or 50 or 80)) return;
		float side = Timer == 50 ? 1f : -1f;
		float tint = WorldGen.crimson ? 4f : 3f;
		for (int row = -1; row <= 1; row++)
			Spawn<OracleInk>(target.Center + new Vector2(side * 560f, row * 90f + (Timer - 50) * 0.6f), new Vector2(-side * 6f, 0f), 35f, tint);
		Play(Terraria.ID.SoundID.Item21 with { Pitch = -0.3f }, target.Center);
	}
}
