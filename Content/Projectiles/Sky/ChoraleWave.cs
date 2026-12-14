using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Harmonic ripple that lures non-boss enemies toward its focal point and deals bonus damage to bosses.</summary>
public class ChoraleWave : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 65;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 26;
	}

	public override void AI() {
		Projectile.velocity *= 0.965f;
		Projectile.rotation += 0.12f;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.65f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		SongAffliction.ModifyBossDamage(target, ref modifiers);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Vector2 focus = new(Projectile.ai[0], Projectile.ai[1]);
		SongAffliction.Apply(target, SongAffliction.ModeChorale, focus, 180);
	}
}
