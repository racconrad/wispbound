using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// The wisp has no body: the flame and its three motes are drawn entirely by code.
public partial class TrinityWisp
{
	internal static readonly GuardianElement[] Elements = { GuardianElement.Forest, GuardianElement.Ocean, GuardianElement.Desert };

	private static Color Blend(float turn) {
		float at = turn % 3f;
		int from = (int)at;
		return Color.Lerp(Elements[from].Mid, Elements[(from + 1) % 3].Mid, at - from);
	}

	private void Burn() {
		if (Main.dedServ || Main.GameUpdateCount % 3 != 0) return;
		int pick = (int)(Main.GameUpdateCount / 3 % 3);
		new GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(7f, 7f),
			new Vector2(0f, -1.1f) - Projectile.velocity * 0.15f, Elements[pick].Mid, 0.55f, 22).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		SpriteBatch batch = Main.spriteBatch;
		Vector2 center = Projectile.Center - Main.screenPosition;
		float time = (float)Main.GameUpdateCount * 0.1f;
		Color flame = Blend(time * 0.25f);

		VfxTextures.Bloom(batch, center, flame, 34f, 0.55f);
		for (int i = -2; i <= 2; i++) {
			float height = 34f - Math.Abs(i) * 8f + MathF.Sin(time * 2f + i * 1.9f) * 5f;
			Vector2 tongue = center + new Vector2(i * 4f + MathF.Sin(time + i) * 2f, -height * 0.3f);
			VfxArt.Flare(batch, tongue, flame, MathHelper.PiOver2 + i * 0.12f, new Vector2(height, 11f), 0.9f);
		}
		VfxTextures.Bloom(batch, center, Color.White, 11f, 0.9f);

		for (int i = 0; i < 3; i++) {
			float angle = time * 0.6f + i * MathHelper.TwoPi / 3f;
			Vector2 at = center + new Vector2(MathF.Cos(angle) * 24f, MathF.Sin(angle) * 11f);
			VfxTextures.Bloom(batch, at, Elements[i].Mid, 9f, 0.95f);
			VfxArt.Ring(batch, at, Elements[i].Light, 0f, 4f, 0.9f);
		}
		return false;
	}
}
