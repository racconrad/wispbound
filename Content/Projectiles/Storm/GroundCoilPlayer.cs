using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Weapons.Storm;

namespace Wispbound.Content.Projectiles.Storm;

public class GroundCoilPlayer : ModPlayer
{
	private const float FullDistance = 900f;
	private const float DrainPerTick = 1f / 180f;
	private const float TeleportJump = 32f;

	// Local-only: the arc spawned by Shoot carries the result, so remote clients never need the charge.
	private float charge;

	public float Release() {
		float released = charge;
		charge = 0f;
		return released;
	}

	public override void UpdateDead() => charge = 0f;

	public override void PostUpdate() {
		if (Main.myPlayer != Player.whoAmI)
			return;

		float moved = Math.Abs(Player.position.X - Player.oldPosition.X);
		bool running = moved > 1f && moved < TeleportJump && !Player.dead && Player.HeldItem.type == ModContent.ItemType<GroundCoil>();
		charge = Math.Clamp(charge + (running ? moved / FullDistance : -DrainPerTick), 0f, 1f);

		if (!Main.dedServ && charge > 0.1f && Main.rand.NextFloat() < charge * 0.4f)
			VfxArt.SpawnDust(Player.Center + Main.rand.NextVector2Circular(14f, 22f), Main.rand.NextVector2Circular(1f, 1f), DustID.TintableDustLighted, BossColors.Storm, 1f);
	}
}
