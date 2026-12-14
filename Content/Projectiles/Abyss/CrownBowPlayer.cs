using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Abyss;

// Bolts landed on each enemy; runs on the shooter's client only.
public class CrownBowPlayer : ModPlayer
{
	private const int BoltsPerSword = 3;
	private const float Drop = 240f;
	private readonly int[] hits = new int[Main.maxNPCs];

	public void Count(Projectile bolt, NPC target) {
		if (++hits[target.whoAmI] < BoltsPerSword)
			return;
		hits[target.whoAmI] = 0;
		Projectile.NewProjectile(bolt.GetSource_FromThis(), target.Center - new Vector2(0f, Drop), new Vector2(0f, 22f),
			ModContent.ProjectileType<CrownSword>(), Math.Max(1, (int)(bolt.damage * 1.5f)), bolt.knockBack * 2f,
			Player.whoAmI);
	}
}
