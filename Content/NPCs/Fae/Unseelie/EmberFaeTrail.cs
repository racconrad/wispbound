using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public class EmberFaeTrail : ModProjectile
{
	public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

	public override void SetDefaults() {
		Projectile.width = 14;
		Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.friendly = false;
		Projectile.timeLeft = 72;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = false;
		Projectile.penetrate = -1;
	}

	public override void AI() {
		Projectile.velocity *= 0.94f;
		Projectile.velocity.Y -= 0.015f;
		Lighting.AddLight(Projectile.Center, 0.7f, 0.32f, 0.08f);
		if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(6)) {
			Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f),
				DustID.Torch, new Vector2(0f, -0.6f), 60, default, 0.9f);
			d.noGravity = true;
		}
		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % 4;
		}
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
		target.AddBuff(BuffID.OnFire, 120);

	public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft / 72f);
}

public class CinderRibbonEmber : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;
	public override string Texture => "Wispbound/Content/NPCs/Fae/Unseelie/EmberFaeTrail";

	public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

	public override void SetDefaults() {
		Projectile.width = 16;
		Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.hostile = false;
		Projectile.timeLeft = 60;
		Projectile.tileCollide = false;
		Projectile.penetrate = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Projectile.velocity *= 0.92f;
		Lighting.AddLight(Projectile.Center, 0.65f, 0.28f, 0.06f);
		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % 4;
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.AddBuff(BuffID.OnFire, 180);
		if (!Main.dedServ)
			SoundEngine.PlaySound(SoundID.Item20 with { Pitch = 0.45f, Volume = 0.3f }, Projectile.Center);
	}

	public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft / 60f);
}
