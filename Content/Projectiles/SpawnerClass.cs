using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles;

// Shared helpers need the damage class of whatever fired them; this reads it from the spawn source.
internal static class SpawnerClass
{
	public static void Inherit(Projectile projectile, IEntitySource source) {
		DamageClass spawner = source switch {
			EntitySource_ItemUse use => use.Item.DamageType,
			EntitySource_Parent { Entity: Projectile parent } => parent.DamageType,
			_ => null
		};
		if (spawner != null && spawner != DamageClass.Default) projectile.DamageType = spawner;
	}
}
