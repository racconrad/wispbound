using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Storm;

namespace Wispbound.Content.Projectiles.Storm;

// One unseen minion per slot spent on the raiju, as the desert tiger does: their number is its level.
public class RaijuCharge : ModProjectile
{
	public override string Texture => "Wispbound/Content/Projectiles/Storm/RaijuMinion";

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		Terraria.ID.ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.minion = Projectile.netImportant = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 2;
	}

	public override bool? CanCutTiles() => false;
	public override bool? CanDamage() => false;
	public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<RaijuBuff>()))
			Projectile.timeLeft = 2;
		Projectile.Center = owner.Center;
	}
}
