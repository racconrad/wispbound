using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>The Archive Scribe's quill: one straight throw, drawn as a pale feather with a short tail.</summary>
public class QuillBolt : ModProjectile
{
	private static readonly Color Feather = new(190, 240, 255);

	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.tileCollide = true;
		Projectile.timeLeft = 150;
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		Vector2 tail = at - Projectile.velocity.SafeNormalize(Vector2.UnitX) * 26f;
		VfxArt.Line(Main.spriteBatch, at, tail, new Color(70, 60, 130), 10f, 0.8f);
		VfxArt.Line(Main.spriteBatch, at, tail, Feather, 6f, 1f);
		return false;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (!Main.dedServ && Main.rand.NextBool(3))
			VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, Feather, 1f, ambient: false);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) PixelFx.Pop(Projectile.Center, Feather, 0.6f, 5);
	}
}
