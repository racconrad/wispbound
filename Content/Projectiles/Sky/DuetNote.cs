using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Songbird duet note: grounds and disorients non-boss enemies, or deals bonus damage to bosses.</summary>
public class DuetNote : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 100;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 15;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.X * 0.05f;
		Lighting.AddLight(Projectile.Center, 0.45f, 0.55f, 0.65f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		SongAffliction.ModifyBossDamage(target, ref modifiers);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		SongAffliction.Apply(target, SongAffliction.ModeDuet, Projectile.Center, 150);
}
