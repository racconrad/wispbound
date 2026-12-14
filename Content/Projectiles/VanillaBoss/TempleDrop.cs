using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.VanillaBoss;

/// <summary>A block of the temple roof that shakes loose over a marked spot. ai[0] is the floor, ai[1] how long it holds.</summary>
public class TempleRubble : ModProjectile
{
	private bool Falling => Projectile.localAI[0] > Projectile.ai[1];

	public override string Texture => "Terraria/Images/Item_" + ItemID.LihzahrdBrick;

	/// <summary>Underside of the first roof above a point, or a point well over it where there is none.</summary>
	internal static float Roof(float x, float from) {
		int column = (int)(x / 16f), start = (int)(from / 16f) - 3;
		for (int y = start; y > start - 45; y--)
			if (WorldGen.InWorld(column, y, 2) && WorldGen.SolidTile(column, y))
				return (y + 1) * 16f + 16f;
		return from - 380f;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 32;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 300;
	}

	public override bool ShouldUpdatePosition() => Falling;

	public override bool? CanDamage() => Falling ? null : false;

	public override void AI() {
		Projectile.localAI[0]++;
		if (!Falling) {
			// Grit trickles from the crack and the spot below glints.
			if (!Main.dedServ) {
				Dust.NewDust(Projectile.position, 32, 8, DustID.Stone, 0f, 2f);
			}
			return;
		}
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.8f, 18f);
		PixelTrail.Emit(Projectile.Center, Projectile.velocity, DustID.GoldFlame, 10f, 1.5f);
		if (Projectile.Bottom.Y >= Projectile.ai[0])
			Projectile.Kill();
	}

	public override void OnKill(int timeLeft) {
		SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
		for (int i = 0; i < 16; i++)
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Golden);
	}

	public override bool PreDraw(ref Color lightColor) {
		Color gold = new(255, 190, 50);
		DangerGlow.Halo(Projectile.Center, gold, Falling ? 70f : 46f);
		lightColor = Color.White;
		Main.instance.LoadTiles(TileID.LihzahrdBrick);
		Texture2D sheet = TextureAssets.Tile[TileID.LihzahrdBrick].Value;
		Vector2 corner = Projectile.position - Main.screenPosition;
		for (int i = Falling ? 3 : 0; i >= 0; i--) {
			Color tint = i == 0 ? lightColor : new Color(gold.R, gold.G, gold.B, 0) * (0.5f / i);
			Vector2 back = new(0f, Projectile.velocity.Y * i * 1.4f);
			for (int x = 0; x < 2; x++)
				for (int y = 0; y < 2; y++)
					Main.spriteBatch.Draw(sheet, corner - back + new Vector2(x, y) * 16f, new Rectangle(18, 18, 16, 16), tint);
		}
		return false;
	}
}
