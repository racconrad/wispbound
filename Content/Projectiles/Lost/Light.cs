using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Lost;

// What the awakened relics share: their two lights (blue when restored, gold when true) and how they spawn.
internal static class Light
{
	public static readonly Color Blue = new(110, 160, 255), Gold = new(255, 205, 90);

	public static Color Of(float gold) => gold > 0f ? Gold : Blue;

	public static NPC Nearest(Vector2 from, float range) {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(from) < range) (best, range) = (npc, npc.Distance(from));
		return best;
	}

	public static void Spawn<T>(IEntitySource source, Vector2 at, Vector2 velocity, int damage, float knockback, int owner,
		DamageClass type, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile {
		int index = Projectile.NewProjectile(source, at, velocity, ModContent.ProjectileType<T>(), damage, knockback, owner, ai0, ai1);
		Main.projectile[index].DamageType = type;
	}

	public static void Trail(Projectile projectile, Color color) {
		Lighting.AddLight(projectile.Center, color.ToVector3());
		if (Main.rand.NextBool(2))
			new SparkParticle(projectile.Center, -projectile.velocity * 0.1f, Color.Lerp(color, Color.White, 0.4f), 0.9f, 18, 0.92f).Emit();
	}
}
