using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Abyss;

public class MoonGauntletMinion : GauntletMinion
{
	private const float Drop = 240f;

	protected override Color Glow => new(255, 214, 120);

	protected override void OnSeize(NPC target) => Projectile.NewProjectile(Projectile.GetSource_FromThis(),
		target.Center - new Vector2(0f, Drop), new Vector2(0f, 22f), ModContent.ProjectileType<SeizeSword>(),
		Math.Max(1, (int)(Projectile.damage * 1.5f)), Projectile.knockBack * 2f, Projectile.owner);
}
