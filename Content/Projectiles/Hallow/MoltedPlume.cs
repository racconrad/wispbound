using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Hallow;

/// <summary>Shed behind the player by Zhar-Ptitsa, flares in place, then recalls across the arena toward the bird.</summary>
public class MoltedPlume : ModProjectile
{
	private const int DriftTicks = 26;
	private const int TelegraphEnd = 68;
	private ref float ParentIndex => ref Projectile.ai[0];
	private ref float Stagger => ref Projectile.ai[1];
	private ref float Timer => ref Projectile.localAI[0];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
	}

	public override bool? CanDamage() => Timer > TelegraphEnd + Stagger;

	public override void AI() {
		Timer++;
		Lighting.AddLight(Projectile.Center, 0.7f, 0.4f, 0.25f);
		float fireTick = TelegraphEnd + Stagger;

		if (Timer <= DriftTicks) {
			Projectile.velocity *= 0.9f;
			Projectile.rotation += 0.14f;
			return;
		}

		if (Timer < fireTick) {
			Projectile.velocity *= 0.85f;
			Vector2 aim = RecallTarget() - Projectile.Center;
			Projectile.rotation = aim.ToRotation() + MathHelper.PiOver4;
			if (Main.netMode != NetmodeID.Server && Timer % 4 == 0) {
				Vector2 dir = aim.SafeNormalize(Vector2.UnitX);
				VfxArt.SpawnDust(Projectile.Center + dir * 10f, dir * 3.5f, DustID.TintableDustLighted, FallenFeather.Gold, 1.15f);
			}
			return;
		}

		if (Timer == fireTick) {
			Vector2 dir = (RecallTarget() - Projectile.Center).SafeNormalize(Vector2.UnitX);
			Projectile.velocity = dir * 11.5f;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.5f, Volume = 0.6f }, Projectile.Center);
		}

		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
		if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2))
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(0.2f, 0.2f),
				DustID.TintableDustLighted, FallenFeather.Gold, 1f);
	}

	private Vector2 RecallTarget() {
		int idx = (int)ParentIndex;
		if (idx >= 0 && idx < Main.maxNPCs && Main.npc[idx].active)
			return Main.npc[idx].Center;
		int nearest = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
		return Main.player[nearest].Center;
	}
}
