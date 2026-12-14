using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Events;

/// <summary>The Bailiff's weighted net: a wide lob that slows whoever it catches.</summary>
public class SeizureNet : ModProjectile
{
	public const float Gravity = 0.25f;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 36;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 120;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		Projectile.velocity.Y += Gravity;
		Projectile.rotation += 0.15f;
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Slow, 120);
}
