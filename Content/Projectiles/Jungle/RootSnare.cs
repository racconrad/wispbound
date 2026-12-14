using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Jungle;

public class RootSnare : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = 28;
		Projectile.height = 24;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 120;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override void AI() {
		int idx = (int)Projectile.ai[0];
		if (idx >= 0 && idx < Main.maxNPCs && Main.npc[idx].active && !Main.npc[idx].friendly) {
			Projectile.Bottom = Main.npc[idx].Bottom;
		}
		else {
			Projectile.Kill();
			return;
		}
		if (!Main.dedServ && Main.rand.NextBool(8))
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.JungleGrass, 0f, -0.5f);
	}
}
