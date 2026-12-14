using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Corruption;

namespace Wispbound.Content.Projectiles.Corruption;

public class LikhoHexBolt : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 90;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		target.GetGlobalNPC<MisfortuneNPC>().MisfortuneTicks = 300;
}
