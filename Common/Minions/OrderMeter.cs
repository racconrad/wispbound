using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Minions;

public class OrderShot : GlobalProjectile
{
	public override bool InstancePerEntity => true;

	internal bool Ordered;

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (projectile.owner != Main.myPlayer || !projectile.CountsAsClass(DamageClass.Summon)) return;
		OrderMeter.Total += damageDone;
		if (Ordered) OrderMeter.Orders += damageDone;
	}
}

// How much of the summoner's damage the orders make, since the last reset.
internal static class OrderMeter
{
	public static long Orders, Total;
}
