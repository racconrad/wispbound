using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Snow;

public partial class SpectralFae
{
	private static readonly Color Frost = new(214, 234, 235);
	private static readonly Color Ice = new(29, 203, 222);
	private bool born;

	private void Haunt() {
		if (Main.dedServ) return;
		if (!born) {
			born = true;
			Burst(Projectile.Center, 14);
		}
		if (Main.rand.NextBool(6))
			FlakeParticle.Spawn(Flake.Snow, Projectile.Center + Main.rand.NextVector2Circular(12f, 10f),
				new Vector2(0f, -0.3f), Main.rand.NextBool() ? Frost : Ice, 36, 0.02f);
		Lighting.AddLight(Projectile.Center, 0.12f, 0.3f, 0.4f);
	}

	private static void Burst(Vector2 at, int flakes) {
		new RingParticle(at, Ice, 4f, 28f, 16).Emit();
		FlakeParticle.Spray(Flake.Snow, at, Frost, flakes, 3f, 0.06f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!Main.dedServ) Burst(Vector2.Clamp(Projectile.Center, target.TopLeft, target.BottomRight), 6);
	}

	// Trail, rim light and a see-through body. Colours with no alpha add light.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D sheet = TextureAssets.Projectile[Type].Value;
		Rectangle frame = sheet.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
		Vector2 origin = frame.Size() * 0.5f;
		Vector2 offset = Projectile.Size * 0.5f - Main.screenPosition;

		void Copy(Vector2 at, Color color) =>
			Main.EntitySpriteDraw(sheet, at, frame, color, 0f, origin, 1f, SpriteEffects.None);

		for (int i = Projectile.oldPos.Length - 1; i > 0; i -= 2)
			if (Projectile.oldPos[i] != Vector2.Zero)
				Copy(Projectile.oldPos[i] + offset, new Color(60, 160, 230, 0) * (0.5f * (1f - i / 8f)));
		Vector2 here = Projectile.position + offset;
		for (int i = 0; i < 4; i++)
			Copy(here + (i * MathHelper.PiOver2).ToRotationVector2() * 2f, new Color(40, 140, 220, 0) * 0.45f);
		Copy(here, new Color(170, 232, 255) * 0.78f);
		return false;
	}
}
