using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public abstract partial class BossPatternNPC
	{
		// A part of the boss rushes along a shown path, or glides quietly when it carries no damage.
		protected static void Carry(NPC npc, NPC part, Vector2 velocity, int wait, int run, int life, int damage) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), part.Center, velocity, ModContent.ProjectileType<PartMove>(),
				damage > 0 ? Scaled(npc, damage) : 0, 0f, Main.myPlayer, part.whoAmI, wait, run * 1000 + life);
	}
}
