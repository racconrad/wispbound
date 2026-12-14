using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Storm;

public class LightningRodPlayer : ModPlayer
{
	private const int MaxPerEnemy = 3;
	private const int MaxTotal = 6;
	private const int ChainTicks = 180;
	private const float LinkRange = 700f;

	private int chainLeft;
	private int arcDamage;

	public void Anchor(Projectile rod, NPC target) {
		List<Projectile> others = Stuck(rod);
		Projectile oldest = null;
		Projectile oldestOnHost = null;
		int onHost = 0;
		foreach (Projectile other in others) {
			if (oldest == null || other.timeLeft < oldest.timeLeft)
				oldest = other;
			if (other.ai[1] != target.whoAmI || other.ai[2] != target.netID)
				continue;
			onHost++;
			if (oldestOnHost == null || other.timeLeft < oldestOnHost.timeLeft)
				oldestOnHost = other;
		}

		if (onHost >= MaxPerEnemy)
			oldestOnHost.Kill();
		else if (others.Count >= MaxTotal)
			oldest.Kill();

		if (chainLeft > 0 || Stuck(null).Count < 3)
			return;

		chainLeft = ChainTicks;
		arcDamage = rod.damage * 3 / 2;
		Pulse(rod.GetSource_FromThis());
	}

	public override void UpdateDead() => chainLeft = 0;

	public override void PostUpdate() {
		if (chainLeft <= 0 || Main.myPlayer != Player.whoAmI)
			return;

		chainLeft--;
		if (chainLeft % 60 == 0 && chainLeft > 0)
			Pulse(Player.GetSource_FromThis());
	}

	private List<Projectile> Stuck(Projectile except) {
		int type = ModContent.ProjectileType<LightningRodShot>();
		List<Projectile> rods = new();
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == Player.whoAmI && shot.type == type && shot != except && shot.ai[0] == 1f)
				rods.Add(shot);
		}
		rods.Sort((a, b) => a.identity.CompareTo(b.identity));
		return rods;
	}

	private void Pulse(Terraria.DataStructures.IEntitySource source) {
		List<Projectile> rods = Stuck(null);
		int links = rods.Count > 2 ? rods.Count : rods.Count - 1;
		for (int i = 0; i < links; i++) {
			Vector2 from = rods[i].Center;
			Vector2 span = rods[(i + 1) % rods.Count].Center - from;
			if (span.LengthSquared() < 16f * 16f || span.LengthSquared() > LinkRange * LinkRange)
				continue;
			Projectile.NewProjectile(source, from + span / 2f, Vector2.Zero, ModContent.ProjectileType<RodArc>(),
				arcDamage, 0f, Player.whoAmI, span.X, span.Y);
		}
	}
}
