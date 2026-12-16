using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public abstract partial class BossPatternNPC
	{
		// travel: ticks it moves by its velocity first; arm: ticks it then charges before it goes off.
		protected static void Hazard(NPC npc, MechCharge.Kind kind, Vector2 at, Vector2 velocity, int travel, int arm, int damage) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<MechCharge>(),
				Scaled(npc, damage), 0f, Main.myPlayer, (int)kind, travel, arm);

		protected static void Trail(NPC npc, MechTrail.Look look, int ticks) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<MechTrail>(),
				0, 0f, Main.myPlayer, npc.whoAmI, ticks, (int)look);

		// A part of the boss rushes along a shown path, or glides quietly when it carries no damage.
		protected static void Carry(NPC npc, NPC part, Vector2 velocity, int wait, int run, int life, int damage) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), part.Center, velocity, ModContent.ProjectileType<PartMove>(),
				damage > 0 ? Scaled(npc, damage) : 0, 0f, Main.myPlayer, part.whoAmI, wait, run * 1000 + life);
	}
}
