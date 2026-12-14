using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Resonance
{
	// Chaining different reactions builds a crescendo: each step adds reaction damage and the fifth sets off an
	// eclipse around the target. Repeating a reaction starts over. Lives where reactions resolve (server or solo).
	public class Crescendo : ModPlayer
	{
		public const int Steps = 5, Window = 480;
		private const float PerStep = 0.06f, MoonBonus = 1.25f, EclipseRadius = 320f;

		private int steps;
		private uint lastTick;
		private ReactionId last;

		private int Current => Main.GameUpdateCount - lastTick <= Window ? steps : 0;

		public static int Boost(Player player, Mark aura, Mark trigger, int damage) {
			float mult = 1f + PerStep * player.GetModPlayer<Crescendo>().Current;
			if (MoonFavor.Favors(aura) || MoonFavor.Favors(trigger)) mult *= MoonBonus;
			return (int)(damage * mult);
		}

		public static void Advance(NPC target, Player player, ReactionId reaction, int damage) {
			Crescendo crescendo = player.GetModPlayer<Crescendo>();
			crescendo.steps = reaction == crescendo.last ? 1 : crescendo.Current + 1;
			crescendo.last = reaction;
			crescendo.lastTick = Main.GameUpdateCount;
			bool full = crescendo.steps >= Steps;
			if (full) {
				crescendo.steps = 0;
				crescendo.last = ReactionId.None;
				Eclipse(target, player.whoAmI, damage * 5 / 2);
			}
			CrescendoMotes.Show(player, crescendo.steps);
		}

		private static void Eclipse(NPC target, int owner, int damage) {
			Projectile.NewProjectile(target.GetSource_FromThis(), target.Center, Microsoft.Xna.Framework.Vector2.Zero,
				ModContent.ProjectileType<EclipseBurst>(), 0, 0f, Main.myPlayer);
			foreach (NPC npc in Main.ActiveNPCs)
				if (Resonance.CanMark(npc) && npc.Distance(target.Center) < EclipseRadius)
					ReactionEffects.Strike(npc, owner, damage);
		}
	}
}
