using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Config;

namespace Wispbound.Common.Flails;

/// <summary>Maces build up as they spin: the throw is short and weak, full, or longer and heavier.</summary>
public partial class FlailCharge : GlobalProjectile
{
	// The game's flail states, in ai[0].
	private const float Spinning = 0f, Thrown = 1f;

	private int spin, level = 1;
	private float before;
	private bool spent;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => FlailRules.IsFlail(entity.type);

	public override void PostAI(Projectile projectile) {
		if (!WispboundWorldConfig.Now.Maces) return;
		float state = projectile.ai[0];
		if (state == Spinning) Charge(projectile);
		else if (state == Thrown && before == Spinning && projectile.owner == Main.myPlayer) {
			projectile.velocity *= FlailRules.Reach(level);
			projectile.netUpdate = true;
		}
		before = state;
		Look(projectile);
	}

	private void Charge(Projectile projectile) {
		spin++;
		int now = FlailRules.Level(spin);
		if (now != level) {
			level = now;
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = now == 3 ? 0.4f : -0.2f, Volume = 0.6f }, projectile.Center);
			var (main, edge, _) = FlailLooks.For(projectile.type);
			new RingParticle(projectile.Center, edge, 8f, 40f + now * 14f, 20).Emit();
			new GlowParticle(projectile.Center, Vector2.Zero, main, 0.6f * now, 14).Emit();
		}
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		if (!WispboundWorldConfig.Now.Maces) return;
		if (projectile.ai[0] == Spinning) modifiers.SourceDamage *= 1f + FlailRules.SpinBonus * Math.Min(1f, spin / (float)FlailRules.Full);
		else modifiers.SourceDamage *= FlailRules.Damage(level);
	}

	// Once a throw, and only from a full spin.
	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (spent || level < 3 || projectile.ai[0] == Spinning) return;
		spent = true;
		FlailEffects.Strike(projectile, target);
	}
}
