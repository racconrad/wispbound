using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>Paired spectral jaw summoned left and right of the player by Gashadokuro; telegraphs then claps inward.</summary>
public class BoneJawClap : ModProjectile
{
	internal static readonly Color Shadow = new(160, 100, 230);
	private const int TelegraphTicks = 38;
	private ref float Dir => ref Projectile.ai[0];
	private ref float MeetX => ref Projectile.ai[1];
	private ref float Timer => ref Projectile.localAI[0];

	public override void SetDefaults() {
		Projectile.width = 20;
		Projectile.height = 32;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 90;
	}

	public override bool? CanDamage() => Timer > TelegraphTicks;

	public override void AI() {
		Timer++;
		Projectile.spriteDirection = Dir >= 0f ? -1 : 1;
		Lighting.AddLight(Projectile.Center, 0.35f, 0.2f, 0.55f);

		if (Timer < TelegraphTicks) {
			if (Main.netMode != NetmodeID.Server && Timer % 3 == 0)
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), new Vector2(Dir * 2.5f, 0f),
					DustID.TintableDustLighted, Shadow, 1.1f);
			return;
		}

		if (Timer == TelegraphTicks) {
			Projectile.velocity = new Vector2(Dir * 13.5f, 0f);
			Projectile.netUpdate = true;
		}

		bool passedCenter = Dir > 0f ? Projectile.Center.X >= MeetX - 8f : Projectile.Center.X <= MeetX + 8f;
		if (passedCenter) {
			SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.2f }, Projectile.Center);
			Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft) {
		if (Main.netMode == NetmodeID.Server)
			return;
		for (int i = 0; i < 10; i++) {
			Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
			d.velocity = Main.rand.NextVector2Circular(3.5f, 3.5f);
		}
	}
}
