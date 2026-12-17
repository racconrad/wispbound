using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.Legends;

public partial class PerkEffect
{
	private bool Rainbow => Mode == Kind.Bit && Param == ProjectileID.RainbowRodBullet;

	private (int Dust, Color Light) Style => Mode switch {
		Kind.Burst => Param == (int)Pop ? (DustID.BubbleBurst_Blue, new Color(120, 200, 255)) : (DustID.BlueTorch, new Color(90, 150, 255)),
		Kind.Missile => (DustID.PurpleTorch, new Color(200, 110, 255)),
		Kind.Bit when Param == ProjectileID.CrystalStorm => (DustID.GemAmethyst, new Color(200, 120, 255)),
		Kind.Bit when Rainbow => (DustID.RainbowMk2, Color.White),
		Kind.Bit => (DustID.PurpleTorch, new Color(170, 90, 240)),
		Kind.Bolt => (DustID.Electric, new Color(150, 200, 255)),
		_ => (DustID.Ichor, new Color(255, 200, 60)),
	};

	// Rainbow bits cycle through the spectrum; the rest keep the colour of their light.
	private Color Tint => Rainbow ? Main.hslToRgb(Age * 0.04f % 1f, 1f, 0.6f) : default;

	private void Shed() {
		(int dust, Color light) = Style;
		Lighting.AddLight(Projectile.Center, (Rainbow ? Tint : light).ToVector3() * 0.6f);
		switch (Mode) {
			case Kind.Burst when Age == 1f:
				for (int i = 0; i < 14; i++)
					Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 6f), 60, default, 1.6f).noGravity = true;
				break;
			case Kind.Bolt:
				for (int i = 0; i < 3; i++)
					Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 14f), dust, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.5f).noGravity = true;
				break;
			case Kind.Puddle when Age % 4f == 0f:
				Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-24f, 24f), 2f), dust, new Vector2(0f, -Main.rand.NextFloat(0.4f, 1.2f)), 100, default, 1.3f).noGravity = true;
				break;
			case Kind.Missile or Kind.Bit:
				Dust.NewDustPerfect(Projectile.Center, dust, Vector2.Zero, 60, Tint, 1.3f).noGravity = true;
				break;
		}
	}

	private void Sprite(int projectile, float rotation) {
		Main.instance.LoadProjectile(projectile);
		Texture2D texture = TextureAssets.Projectile[projectile].Value;
		Rectangle frame = texture.Frame(1, Main.projFrames[projectile]);
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White, rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
	}

	public override bool PreDraw(ref Color lightColor) {
		switch (Mode) {
			case Kind.Missile:
				Sprite(ProjectileID.MagicMissile, Projectile.rotation);
				break;
			case Kind.Bit:
				Sprite(Param, Projectile.rotation);
				break;
			case Kind.Burst when Param == (int)Echo:
				// A spectral Muramasa cuts across the enemy and fades.
				Main.instance.LoadItem(ItemID.Muramasa);
				Texture2D blade = TextureAssets.Item[ItemID.Muramasa].Value;
				float fade = Projectile.timeLeft / 12f;
				Main.EntitySpriteDraw(blade, Projectile.Center - Main.screenPosition, null, new Color(110, 170, 255, 0) * fade,
					-1.2f + 2.2f * (1f - fade), blade.Size() / 2f, 1f, SpriteEffects.None);
				break;
		}
		return false;
	}
}
