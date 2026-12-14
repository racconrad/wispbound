using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Sirin's dirge arrow: makes non-boss foes turn and flee, or deals bonus damage to bosses.</summary>
public class DirgeArrow : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.arrow = true;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 240;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.08f;
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Lighting.AddLight(Projectile.Center, 0.35f, 0.5f, 0.7f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		SongAffliction.ModifyBossDamage(target, ref modifiers);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		SongAffliction.Apply(target, SongAffliction.ModeDirge, Main.player[Projectile.owner].Center, 180);
}
