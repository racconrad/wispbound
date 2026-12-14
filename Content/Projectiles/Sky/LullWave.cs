using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Alkonost's lullaby arc: pacifies non-boss enemies and deals bonus damage to bosses.</summary>
public class LullWave : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 32;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Projectile.velocity *= 0.96f;
		Lighting.AddLight(Projectile.Center, 0.55f, 0.5f, 0.25f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		SongAffliction.ModifyBossDamage(target, ref modifiers);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		SongAffliction.Apply(target, SongAffliction.ModeLull, Projectile.Center, 150);
}
