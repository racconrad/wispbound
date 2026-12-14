using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Caverns;
using Wispbound.Content.NPCs.Caverns;

namespace Wispbound.Content.Projectiles.Caverns;

public class LampPellet : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 6;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.timeLeft = 75;
		Projectile.extraUpdates = 1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.35f, 0.18f, 0.04f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer != Projectile.owner)
			return;
		target.GetGlobalNPC<CavernStatus>().Reveal(Projectile.owner);
		target.AddBuff(ModContent.BuffType<Revealed>(), CavernStatus.RevealTicks);
	}
}
