using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Vfx.Weapons;

// Flame trails and bursts for the projectiles of the Lanternist gear.
public sealed class LanternistProjectileFx : GlobalProjectile
{
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override bool AppliesToEntity(Projectile p, bool lateInstantiation) =>
		lateInstantiation && p.ModProjectile is CrescentWave or SpiritArrow or WispMinion or LanternDiscProj or CharmFire;

	public override void PostAI(Projectile p) {
		// ticks between flames; the minion and the charm fire burn brighter while attacking
		int every = p.ModProjectile switch {
			CrescentWave or SpiritArrow => 4,
			LanternDiscProj => 3,
			WispMinion => p.velocity.LengthSquared() > 36f ? 5 : 20,
			_ => p.ai[1] > 0f ? 4 : 18,
		};
		if ((Main.GameUpdateCount + p.whoAmI) % every == 0 && VfxArt.Visible(p.Center, 80f))
			GhostFire.Flame(p.Center + Main.rand.NextVector2Circular(6f, 6f), -p.velocity * 0.08f, Main.rand.NextBool(4));
	}

	public override void OnHitNPC(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) =>
		GhostFire.Burst(target.Center);

	public override void OnKill(Projectile p, int timeLeft) {
		if (p.ModProjectile is CrescentWave or SpiritArrow or CharmFire)
			GhostFire.Ring(p.Center);
	}
}
