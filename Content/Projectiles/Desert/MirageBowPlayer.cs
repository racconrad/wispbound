using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items.Weapons.Desert;

namespace Wispbound.Content.Projectiles.Desert;

/// <summary>Draws faint mirage afterimages of the player 5 tiles to each side while firing MirageBow.</summary>
public class MirageBowPlayer : ModPlayer
{
	private const float MirageOffsetX = 80f;
	private const int FadeTicks = 24;
	private static readonly Color MirageTint = new(255, 232, 176);

	private int mirageTimer;
	private bool drawingMirage;

	public override void PostUpdate() {
		if (Player.HeldItem.type == ModContent.ItemType<MirageBow>() && Player.itemAnimation > 0) {
			if (!Main.dedServ && Player.itemAnimation == Player.itemAnimationMax - 1)
				SpawnMirageDust();
			mirageTimer = FadeTicks;
		}
		else if (mirageTimer > 0) {
			mirageTimer--;
		}
	}

	public override void UpdateDead() => mirageTimer = 0;

	public override void DrawPlayer(Camera camera) {
		if (mirageTimer <= 0 || drawingMirage || Player.dead || !Player.active)
			return;

		float strength = mirageTimer / (float)FadeTicks;
		float shadow = MathHelper.Lerp(0.95f, 0.58f, strength);
		float shimmer = MathF.Sin(Main.GameUpdateCount * 0.35f) * 2f;

		drawingMirage = true;
		try {
			Main.PlayerRenderer.DrawPlayer(camera, Player, Player.position + new Vector2(-MirageOffsetX + shimmer, 0f),
				0f, Player.fullRotationOrigin, shadow);
			Main.PlayerRenderer.DrawPlayer(camera, Player, Player.position + new Vector2(MirageOffsetX - shimmer, 0f),
				0f, Player.fullRotationOrigin, shadow);
		}
		finally {
			drawingMirage = false;
		}
	}

	private void SpawnMirageDust() {
		foreach (float offset in new[] { -MirageOffsetX, MirageOffsetX }) {
			Vector2 center = Player.Center + new Vector2(offset, 0f);
			for (int i = 0; i < 4; i++) {
				VfxArt.SpawnDust(center + Main.rand.NextVector2Circular(10f, 18f), Vector2.UnitY * -0.6f,
					DustID.TintableDustLighted, MirageTint, 0.85f);
			}
		}
	}
}
